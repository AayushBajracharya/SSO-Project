using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthServer.Models
{
    [Table("Users")]
    public class AuthUser
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string Password { get; set; } = string.Empty;  // BCrypt hash

        [Required, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;      // legacy fallback

        [MaxLength(100)]
        public string? ExternalId { get; set; }               // future Google/MS

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }

        // ─── Navigation properties ───────────────────────────────────────────
        public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
        public ICollection<UserAppAccess> AppAccess { get; set; } = [];
    }

    [Table("RefreshTokens")]
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(500)]
        public string Token { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string AppSource { get; set; } = string.Empty; // "LMS" | "SMS"

        public DateTime ExpiresAt { get; set; }

        public bool IsRevoked { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(UserId))]
        public AuthUser User { get; set; } = null!;
    }

    [Table("UserAppAccess")]
    public class UserAppAccess
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(50)]
        public string AppName { get; set; } = string.Empty;   // "LMS" | "SMS"

        [Required, MaxLength(50)]
        public string Role { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public AuthUser User { get; set; } = null!;
    }
}