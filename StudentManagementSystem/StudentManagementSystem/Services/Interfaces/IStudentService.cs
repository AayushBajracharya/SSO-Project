using StudentManagementSystem.DTOs;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIdAsync(int id);
        Task<(bool success, string message, int id)> AddAsync(CreateStudentDto dto, int userId);
        Task<(bool success, string message)> UpdateAsync(int id, UpdateStudentDto dto);
        Task<(bool success, string message)> DeleteAsync(int id);
    }
}