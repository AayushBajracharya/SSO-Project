using StudentManagementSystem.DTOs;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentDto>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<EnrollmentDto>> GetByCourseIdAsync(int courseId);
        Task<(bool success, string message, int id)> EnrollAsync(CreateEnrollmentDto dto);
        Task<(bool success, string message)> UnenrollAsync(int enrollmentId);
    }
}