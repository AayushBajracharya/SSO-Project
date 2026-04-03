using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    [Table("Courses")]
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required, MaxLength(150)]
        public string CourseName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string CourseCode { get; set; } = string.Empty;

        public int Credits { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        // ─── Navigation properties ───────────────────────────────────────────
        public ICollection<Enrollment> Enrollments { get; set; } = [];
        public ICollection<Attendance> Attendances { get; set; } = [];
        public ICollection<Grade> Grades { get; set; } = [];
    }
}