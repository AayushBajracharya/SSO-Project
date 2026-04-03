using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Modles
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        public int AuthorId { get; set; }

        [MaxLength(100)]
        public string? Genre { get; set; }

        [Required]
        [MaxLength(13)]
        public string ISBN { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;

        // Navigation
        public Authors Author { get; set; } = null!;
    }
}
