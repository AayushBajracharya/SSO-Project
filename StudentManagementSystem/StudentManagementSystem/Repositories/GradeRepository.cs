using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;

namespace StudentManagementSystem.Repositories
{
    public class GradeRepository : IGradeRepository
    {
        private readonly SmsDbContext _context;

        public GradeRepository(SmsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId) =>
            await _context.Grades
                .Include(g => g.Course)
                .Where(g => g.StudentId == studentId)
                .ToListAsync();

        public async Task<IEnumerable<Grade>> GetByCourseIdAsync(int courseId) =>
            await _context.Grades
                .Include(g => g.Student)
                .Where(g => g.CourseId == courseId)
                .ToListAsync();

        public async Task<Grade?> GetByIdAsync(int id) =>
            await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Course)
                .FirstOrDefaultAsync(g => g.GradeId == id);

        public async Task<Grade?> GetByStudentAndCourseAsync(int studentId, int courseId) =>
            await _context.Grades
                .FirstOrDefaultAsync(g => g.StudentId == studentId && g.CourseId == courseId);

        public async Task<int> AddAsync(Grade grade)
        {
            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();
            return grade.GradeId;
        }

        public async Task<bool> UpdateAsync(Grade grade)
        {
            var existing = await _context.Grades.FindAsync(grade.GradeId);
            if (existing is null) return false;

            existing.Mark = grade.Mark;
            existing.LetterGrade = grade.LetterGrade;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var grade = await _context.Grades.FindAsync(id);
            if (grade is null) return false;

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}