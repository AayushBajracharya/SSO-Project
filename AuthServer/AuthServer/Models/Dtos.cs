namespace AuthServer.Models
{
    // ─── Inbound ──────────────────────────────────────────────────────────────

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string AppSource { get; set; } = string.Empty; // "LMS" | "SMS"
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string AppName { get; set; } = string.Empty;  // first app to grant
        public string Role { get; set; } = "User";
    }

    public class RefreshRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
        public string AppSource { get; set; } = string.Empty;
    }

    // ─── Outbound ─────────────────────────────────────────────────────────────

    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public UserInfoDto User { get; set; } = new();
    }

    public class UserInfoDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        // Key: AppName ("LMS"/"SMS")  |  Value: Role in that app
        public Dictionary<string, string> Roles { get; set; } = new();
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ApiResponse<T> Ok(T data, string msg = "Success") =>
            new() { Success = true, Message = msg, Data = data };

        public static ApiResponse<T> Fail(string msg) =>
            new() { Success = false, Message = msg };
    }
}