using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories.Interfaces
{
    public interface IGradeRepository
    {
        Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Grade>> GetByCourseIdAsync(int courseId);
        Task<Grade?> GetByIdAsync(int id);
        Task<Grade?> GetByStudentAndCourseAsync(int studentId, int courseId);
        Task<int> AddAsync(Grade grade);
        Task<bool> UpdateAsync(Grade grade);
        Task<bool> DeleteAsync(int id);
    }
}