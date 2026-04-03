using StudentManagementSystem.DTOs;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<CourseDto?> GetByIdAsync(int id);
        Task<(bool success, string message, int id)> AddAsync(CreateCourseDto dto);
        Task<(bool success, string message)> UpdateAsync(int id, UpdateCourseDto dto);
        Task<(bool success, string message)> DeleteAsync(int id);
    }
}