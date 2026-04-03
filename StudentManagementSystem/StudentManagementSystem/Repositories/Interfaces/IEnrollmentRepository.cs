using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<IEnumerable<Enrollment>> GetAllAsync();
        Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Enrollment>> GetByCourseIdAsync(int courseId);
        Task<Enrollment?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int studentId, int courseId);
        Task<int> AddAsync(Enrollment enrollment);
        Task<bool> DeleteAsync(int id);
    }
}