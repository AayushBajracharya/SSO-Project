using AuthServer.Data;
using AuthServer.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Services
{
    public class UserService
    {
        private readonly AuthDbContext _db;
        private readonly TokenService _tokenService;

        public UserService(AuthDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public async Task<(bool success, string message, AuthResponse? response)>
            LoginAsync(LoginRequest request)
        {
            // Load user + app roles in a single query using Include
            var user = await _db.Users
                .Include(u => u.AppAccess)
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

            if (user is null)
                return (false, "Invalid email or password.", null);

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                return (false, "Invalid email or password.", null);

            var appRoles = user.AppAccess.ToDictionary(a => a.AppName, a => a.Role);

            // Fallback to legacy Role column if no app-level roles exist yet
            if (!appRoles.Any() && !string.IsNullOrEmpty(user.Role))
                appRoles[request.AppSource] = user.Role;

            var accessToken = _tokenService.GenerateAccessToken(user, appRoles);
            var refreshToken = _tokenService.GenerateRefreshToken(user.UserId, request.AppSource);

            _db.RefreshTokens.Add(refreshToken);
            user.LastLoginAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return (true, "Login successful.", BuildAuthResponse(user, accessToken, refreshToken.Token, appRoles));
        }

        // ─── Register ──────────────────────────────────────────────────────────
        public async Task<(bool success, string message)>
            RegisterAsync(RegisterRequest request)
        {
            var exists = await _db.Users.AnyAsync(u => u.Email == request.Email);
            if (exists)
                return (false, "Email is already registered.");

            var hashed = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);

            var user = new AuthUser
            {
                Username = request.Username,
                Email = request.Email,
                Password = hashed,
                Role = request.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync(); 

            if (!string.IsNullOrEmpty(request.AppName))
            {
                _db.UserAppAccess.Add(new UserAppAccess
                {
                    UserId = user.UserId,
                    AppName = request.AppName,
                    Role = request.Role
                });
                await _db.SaveChangesAsync();
            }

            return (true, "Registration successful.");
        }

        // ─── Refresh Token ─────────────────────────────────────────────────────
        public async Task<(bool success, string message, AuthResponse? response)>
            RefreshAsync(RefreshRequest request)
        {
            // Load token + user + app roles in one query
            var stored = await _db.RefreshTokens
                .Include(rt => rt.User)
                    .ThenInclude(u => u.AppAccess)
                .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken && !rt.IsRevoked);

            if (stored is null)
                return (false, "Invalid refresh token.", null);

            if (stored.ExpiresAt < DateTime.UtcNow)
                return (false, "Refresh token has expired. Please log in again.", null);

            // Rotate: revoke old, issue new pair
            stored.IsRevoked = true;

            var user = stored.User;
            var appRoles = user.AppAccess.ToDictionary(a => a.AppName, a => a.Role);

            var newAccess = _tokenService.GenerateAccessToken(user, appRoles);
            var newRefresh = _tokenService.GenerateRefreshToken(user.UserId, request.AppSource);

            _db.RefreshTokens.Add(newRefresh);
            await _db.SaveChangesAsync();

            return (true, "Token refreshed.", BuildAuthResponse(user, newAccess, newRefresh.Token, appRoles));
        }

        // ─── Logout ────────────────────────────────────────────────────────────
        public async Task LogoutAsync(string refreshToken, bool allDevices, int userId)
        {
            if (allDevices)
            {
                // Single UPDATE statement — no need to load entities into memory
                await _db.RefreshTokens
                    .Where(rt => rt.UserId == userId && !rt.IsRevoked)
                    .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.IsRevoked, true));
            }
            else
            {
                await _db.RefreshTokens
                    .Where(rt => rt.Token == refreshToken)
                    .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.IsRevoked, true));
            }
        }

        // ─── Get Me ────────────────────────────────────────────────────────────
        public async Task<UserInfoDto?> GetMeAsync(int userId)
        {
            var user = await _db.Users
                .Include(u => u.AppAccess)
                .FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive);

            if (user is null) return null;

            return new UserInfoDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Roles = user.AppAccess.ToDictionary(a => a.AppName, a => a.Role)
            };
        }

        // ─── Helper ────────────────────────────────────────────────────────────
        private AuthResponse BuildAuthResponse(
            AuthUser user, string accessToken, string refreshToken,
            Dictionary<string, string> appRoles) => new()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = _tokenService.GetAccessTokenExpiry(),
                User = new UserInfoDto
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    Roles = appRoles
                }
            };
    }
}