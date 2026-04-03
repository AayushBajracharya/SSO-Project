using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;

namespace StudentManagementSystem.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SmsDbContext _context;

        public StudentRepository(SmsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync() =>
            await _context.Students
                .Where(s => s.IsActive)
                .OrderBy(s => s.FullName)
                .ToListAsync();

        public async Task<Student?> GetByIdAsync(int id) =>
            await _context.Students
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.StudentId == id && s.IsActive);

        public async Task<Student?> GetByEmailAsync(string email) =>
            await _context.Students
                .FirstOrDefaultAsync(s => s.Email == email && s.IsActive);

        public async Task<int> AddAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student.StudentId;
        }

        public async Task<bool> UpdateAsync(Student student)
        {
            var existing = await _context.Students.FindAsync(student.StudentId);
            if (existing is null) return false;

            existing.FullName = student.FullName;
            existing.Email = student.Email;
            existing.Phone = student.Phone;
            existing.Address = student.Address;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student is null) return false;

            // Soft delete — keep the record, just mark inactive
            student.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}