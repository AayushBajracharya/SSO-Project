using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Modles
{
    public class Authors
    {
        [Key]
        public int AuthorID { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        public string? Bio { get; set; }
    }
}
