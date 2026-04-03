namespace StudentManagementSystem.DTOs
{
    public class GradeDto
    {
        public int GradeId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public decimal Mark { get; set; }
        public string LetterGrade { get; set; } = string.Empty;
    }

    public class CreateGradeDto
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public decimal Mark { get; set; }
    }

    public class UpdateGradeDto
    {
        public decimal Mark { get; set; }
    }
}
