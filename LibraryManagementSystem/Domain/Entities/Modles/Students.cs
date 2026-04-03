using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Modles
{
    public class Students
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string ContactNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Department { get; set; }
    }
}
