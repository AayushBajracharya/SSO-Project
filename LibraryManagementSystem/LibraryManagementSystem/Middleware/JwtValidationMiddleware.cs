using System.Security.Claims;
using System.Text.Json;

namespace LibraryManagementSystem.Middleware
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
            // Only process if user is authenticated (JWT already validated by ASP.NET)
            if (context.User.Identity?.IsAuthenticated == true)
            {
                // Extract the app_roles claim set by AuthServer
                // e.g. { "LMS": "Librarian", "SMS": "Student" }
                var appRolesClaim = context.User.FindFirst("app_roles")?.Value;

                if (!string.IsNullOrEmpty(appRolesClaim))
                {
                    try
                    {
                        var appRoles = JsonSerializer.Deserialize<Dictionary<string, string>>(appRolesClaim);

                        // Pull out only the LMS role and add it as a standard Role claim
                        // so [Authorize(Roles = "Admin")] works normally in your controllers
                        if (appRoles != null && appRoles.TryGetValue("LMS", out var lmsRole))
                        {
                            var claims = new[] { new Claim(ClaimTypes.Role, lmsRole) };
                            var identity = new ClaimsIdentity(claims);
                            context.User.AddIdentity(identity);
                        }
                    }
                    catch (JsonException)
                    {
                        // Malformed app_roles claim — reject the request
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsync("Invalid token claims.");
                        return;
                    }
                }
            }

            await _next(context);
        }
    }

    // Extension method for clean registration in Program.cs
    public static class JwtValidationMiddlewareExtensions
    {
        public static IApplicationBuilder UseJwtRoleExtraction(this IApplicationBuilder app)
            => app.UseMiddleware<JwtValidationMiddleware>();
    }
}