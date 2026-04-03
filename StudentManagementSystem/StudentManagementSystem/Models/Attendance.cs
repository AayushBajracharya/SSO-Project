using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    [Table("Attendance")]
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }
        public int CourseId { get; set; }

        public DateTime Date { get; set; }

        [Required, MaxLength(10)]
        public string Status { get; set; } = string.Empty; // "Present" | "Absent" | "Late"

        // ─── Navigation properties ───────────────────────────────────────────
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; } = null!;

        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; } = null!;
    }
}