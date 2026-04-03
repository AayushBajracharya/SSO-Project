using System.Security.Claims;
using AuthServer.Models;
using AuthServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthServer.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthController(UserService userService)
        {
            _userService = userService;
        }

        // POST /auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(ApiResponse<string>.Fail("Email and password are required."));

            var (success, message, response) = await _userService.LoginAsync(request);

            if (!success)
                return Unauthorized(ApiResponse<string>.Fail(message));

            return Ok(ApiResponse<AuthResponse>.Ok(response!, message));
        }

        // POST /auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.Username))
                return BadRequest(ApiResponse<string>.Fail("Username, email and password are required."));

            var (success, message) = await _userService.RegisterAsync(request);

            if (!success)
                return Conflict(ApiResponse<string>.Fail(message));

            return Ok(ApiResponse<string>.Ok("User registered.", message));
        }

        // POST /auth/refresh
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest(ApiResponse<string>.Fail("Refresh token is required."));

            var (success, message, response) = await _userService.RefreshAsync(request);

            if (!success)
                return Unauthorized(ApiResponse<string>.Fail(message));

            return Ok(ApiResponse<AuthResponse>.Ok(response!, message));
        }

        // POST /auth/logout
        [HttpPost("logout"), Authorize]
        public async Task<IActionResult> Logout([FromBody] string refreshToken, [FromQuery] bool allDevices = false)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                           ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized(ApiResponse<string>.Fail("Invalid token."));

            await _userService.LogoutAsync(refreshToken, allDevices, userId);
            return Ok(ApiResponse<string>.Ok("Logged out successfully."));
        }

        // GET /auth/me
        [HttpGet("me"), Authorize]
        public async Task<IActionResult> Me()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                           ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized(ApiResponse<string>.Fail("Invalid token."));

            var userInfo = await _userService.GetMeAsync(userId);

            if (userInfo is null)
                return NotFound(ApiResponse<string>.Fail("User not found."));

            return Ok(ApiResponse<UserInfoDto>.Ok(userInfo));
        }
    }
}