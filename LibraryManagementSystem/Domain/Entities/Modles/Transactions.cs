using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Modles
{
    public class Transactions
    {
        [Key]
        public int TransactionId { get; set; }
        public int StudentId { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        [Required]
        [MaxLength(10)]
        public string TransactionType { get; set; } = string.Empty; 
        public DateTime Date { get; set; }
        public string? StudentName { get; set; }
        public string? Username { get; set; }
        public string? BookTitle { get; set; }
        public Students Student { get; set; } = null!;
        public Users User { get; set; } = null!;
        public Books Book { get; set; } = null!;
    }
}
