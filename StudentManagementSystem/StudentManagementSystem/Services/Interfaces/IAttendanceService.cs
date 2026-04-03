using StudentManagementSystem.DTOs;

namespace StudentManagementSystem.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<IEnumerable<AttendanceDto>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<AttendanceDto>> GetByCourseAndDateAsync(int courseId, DateTime date);
        Task<(bool success, string message, int id)> MarkAsync(CreateAttendanceDto dto);
        Task<(bool success, string message)> UpdateAsync(int id, string status);
    }
}