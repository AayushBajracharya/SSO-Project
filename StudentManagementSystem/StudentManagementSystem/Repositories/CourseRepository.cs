using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;

namespace StudentManagementSystem.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly SmsDbContext _context;

        public CourseRepository(SmsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAllAsync() =>
            await _context.Courses
                .OrderBy(c => c.CourseName)
                .ToListAsync();

        public async Task<Course?> GetByIdAsync(int id) =>
            await _context.Courses
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(c => c.CourseId == id);

        public async Task<int> AddAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course.CourseId;
        }

        public async Task<bool> UpdateAsync(Course course)
        {
            var existing = await _context.Courses.FindAsync(course.CourseId);
            if (existing is null) return false;

            existing.CourseName = course.CourseName;
            existing.CourseCode = course.CourseCode;
            existing.Credits = course.Credits;
            existing.Description = course.Description;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course is null) return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}