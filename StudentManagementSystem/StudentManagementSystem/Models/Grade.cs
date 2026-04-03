using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    [Table("Grades")]
    public class Grade
    {
        [Key]
        public int GradeId { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public decimal Mark { get; set; }  

        [MaxLength(2)]
        public string LetterGrade { get; set; } = string.Empty; // "A" | "B" | "C" | "D" | "F"

        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; } = null!;

        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; } = null!;
    }
}