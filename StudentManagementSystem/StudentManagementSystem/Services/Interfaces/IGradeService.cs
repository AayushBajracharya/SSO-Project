using StudentManagementSystem.DTOs;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IGradeService
    {
        Task<IEnumerable<GradeDto>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<GradeDto>> GetByCourseIdAsync(int courseId);
        Task<(bool success, string message, int id)> AddAsync(CreateGradeDto dto);
        Task<(bool success, string message)> UpdateAsync(int id, UpdateGradeDto dto);
    }
}