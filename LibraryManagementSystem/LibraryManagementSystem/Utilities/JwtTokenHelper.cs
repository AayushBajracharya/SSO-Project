using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace LibraryManagementSystem.Utilities
{
    public class JwtTokenHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtTokenHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int GetCurrentUserId()
        {
            var claim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)
                         ?? _httpContextAccessor.HttpContext?.User.FindFirst("sub");

            return int.TryParse(claim?.Value, out var id) ? id : 0;
        }

        public string GetCurrentUserEmail()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value
                   ?? string.Empty;
        }

        public string GetCurrentUserRole()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value
                   ?? string.Empty;
        }
    }
}