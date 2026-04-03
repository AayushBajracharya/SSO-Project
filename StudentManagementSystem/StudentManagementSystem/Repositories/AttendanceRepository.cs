using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;

namespace StudentManagementSystem.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly SmsDbContext _context;

        public AttendanceRepository(SmsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId) =>
            await _context.Attendances
                .Include(a => a.Course)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

        public async Task<IEnumerable<Attendance>> GetByCourseIdAsync(int courseId) =>
            await _context.Attendances
                .Include(a => a.Student)
                .Where(a => a.CourseId == courseId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

        public async Task<IEnumerable<Attendance>> GetByCourseAndDateAsync(int courseId, DateTime date) =>
            await _context.Attendances
                .Include(a => a.Student)
                .Where(a => a.CourseId == courseId && a.Date.Date == date.Date)
                .ToListAsync();

        public async Task<Attendance?> GetByIdAsync(int id) =>
            await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AttendanceId == id);

        public async Task<bool> ExistsAsync(int studentId, int courseId, DateTime date) =>
            await _context.Attendances
                .AnyAsync(a => a.StudentId == studentId
                            && a.CourseId == courseId
                            && a.Date.Date == date.Date);

        public async Task<int> AddAsync(Attendance attendance)
        {
            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();
            return attendance.AttendanceId;
        }

        public async Task<bool> UpdateAsync(Attendance attendance)
        {
            var existing = await _context.Attendances.FindAsync(attendance.AttendanceId);
            if (existing is null) return false;

            existing.Status = attendance.Status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance is null) return false;

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}