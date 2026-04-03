using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AuthServer.Models;
using Microsoft.IdentityModel.Tokens;

namespace AuthServer.Services
{
    public class TokenService
    {
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string[] _audiences;
        private readonly int _accessTokenMinutes;
        private readonly int _refreshTokenDays;

        public TokenService(IConfiguration config)
        {
            _secretKey = config["Jwt:SecretKey"] ?? throw new Exception("Jwt:SecretKey missing");
            _issuer = config["Jwt:Issuer"] ?? "AuthServer";
            _audiences = config.GetSection("Jwt:Audiences").Get<string[]>() ?? ["LMS", "SMS"];
            _accessTokenMinutes = int.Parse(config["Jwt:AccessTokenMinutes"] ?? "15");
            _refreshTokenDays = int.Parse(config["Jwt:RefreshTokenDays"] ?? "7");
        }

        public string GenerateAccessToken(AuthUser user, Dictionary<string, string> appRoles)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var rolesJson = JsonSerializer.Serialize(appRoles);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("username", user.Username),
                new Claim("app_roles", rolesJson),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: null,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(_accessTokenMinutes),
                signingCredentials: creds
            );

            foreach (var aud in _audiences)
                token.Payload.AddClaim(new Claim(JwtRegisteredClaimNames.Aud, aud));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public RefreshToken GenerateRefreshToken(int userId, string appSource)
        {
            var randomBytes = new byte[64];
            RandomNumberGenerator.Fill(randomBytes);

            return new RefreshToken
            {
                UserId = userId,
                Token = Convert.ToBase64String(randomBytes),
                AppSource = appSource,
                ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenDays),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            };
        }

        public DateTime GetAccessTokenExpiry() =>
            DateTime.UtcNow.AddMinutes(_accessTokenMinutes);
    }
}