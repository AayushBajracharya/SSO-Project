using System.Security.Claims;
using System.Text.Json;

namespace StudentManagementSystem.Middleware
{
    public class JwtValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var appRolesClaim = context.User.FindFirst("app_roles")?.Value;

                if (!string.IsNullOrEmpty(appRolesClaim))
                {
                    try
                    {
                        var appRoles = JsonSerializer.Deserialize<Dictionary<string, string>>(appRolesClaim);

                        // ← reads "SMS" role — this is the only difference from LMS middleware
                        if (appRoles != null && appRoles.TryGetValue("SMS", out var smsRole))
                        {
                            var claims = new[] { new Claim(ClaimTypes.Role, smsRole) };
                            var identity = new ClaimsIdentity(claims);
                            context.User.AddIdentity(identity);
                        }
                    }
                    catch (JsonException)
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsync("Invalid token claims.");
                        return;
                    }
                }
            }

            await _next(context);
        }
    }

    public static class JwtValidationMiddlewareExtensions
    {
        public static IApplicationBuilder UseJwtRoleExtraction(this IApplicationBuilder app)
            => app.UseMiddleware<JwtValidationMiddleware>();
    }
}