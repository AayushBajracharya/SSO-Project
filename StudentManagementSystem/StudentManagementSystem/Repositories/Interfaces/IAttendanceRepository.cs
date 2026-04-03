using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Attendance>> GetByCourseIdAsync(int courseId);
        Task<IEnumerable<Attendance>> GetByCourseAndDateAsync(int courseId, DateTime date);
        Task<Attendance?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int studentId, int courseId, DateTime date);
        Task<int> AddAsync(Attendance attendance);
        Task<bool> UpdateAsync(Attendance attendance);
        Task<bool> DeleteAsync(int id);
    }
}