using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services
{
    public class GradeService : IGradeService
    {
        private readonly IGradeRepository _repo;

        public GradeService(IGradeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<GradeDto>> GetByStudentIdAsync(int studentId)
        {
            var grades = await _repo.GetByStudentIdAsync(studentId);
            return grades.Select(ToDto);
        }

        public async Task<IEnumerable<GradeDto>> GetByCourseIdAsync(int courseId)
        {
            var grades = await _repo.GetByCourseIdAsync(courseId);
            return grades.Select(ToDto);
        }

        public async Task<(bool success, string message, int id)> AddAsync(CreateGradeDto dto)
        {
            var existing = await _repo.GetByStudentAndCourseAsync(dto.StudentId, dto.CourseId);
            if (existing is not null)
                return (false, "Grade already exists for this student in this course. Use update instead.", 0);

            var grade = new Grade
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                Mark = dto.Mark,
                LetterGrade = CalculateLetterGrade(dto.Mark)  // auto-calculated
            };

            var id = await _repo.AddAsync(grade);
            return (true, "Grade added successfully.", id);
        }

        public async Task<(bool success, string message)> UpdateAsync(int id, UpdateGradeDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null)
                return (false, "Grade not found.");

            existing.Mark = dto.Mark;
            existing.LetterGrade = CalculateLetterGrade(dto.Mark);  // recalculate on update

            await _repo.UpdateAsync(existing);
            return (true, "Grade updated successfully.");
        }

        // ─── Auto-calculate letter grade from mark ────────────────────────────
        private static string CalculateLetterGrade(decimal mark) => mark switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };

        private static GradeDto ToDto(Grade g) => new()
        {
            GradeId = g.GradeId,
            StudentId = g.StudentId,
            StudentName = g.Student?.FullName ?? string.Empty,
            CourseId = g.CourseId,
            CourseName = g.Course?.CourseName ?? string.Empty,
            Mark = g.Mark,
            LetterGrade = g.LetterGrade
        };
    }
}