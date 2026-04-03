using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repo;

        public AttendanceService(IAttendanceRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AttendanceDto>> GetByStudentIdAsync(int studentId)
        {
            var records = await _repo.GetByStudentIdAsync(studentId);
            return records.Select(ToDto);
        }

        public async Task<IEnumerable<AttendanceDto>> GetByCourseAndDateAsync(int courseId, DateTime date)
        {
            var records = await _repo.GetByCourseAndDateAsync(courseId, date);
            return records.Select(ToDto);
        }

        public async Task<(bool success, string message, int id)> MarkAsync(CreateAttendanceDto dto)
        {
            var validStatuses = new[] { "Present", "Absent", "Late" };
            if (!validStatuses.Contains(dto.Status))
                return (false, "Status must be Present, Absent, or Late.", 0);

            var alreadyMarked = await _repo.ExistsAsync(dto.StudentId, dto.CourseId, dto.Date);
            if (alreadyMarked)
                return (false, "Attendance already marked for this student on this date.", 0);

            var attendance = new Attendance
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                Date = dto.Date.Date,  
                Status = dto.Status
            };

            var id = await _repo.AddAsync(attendance);
            return (true, "Attendance marked successfully.", id);
        }

        public async Task<(bool success, string message)> UpdateAsync(int id, string status)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null)
                return (false, "Attendance record not found.");

            existing.Status = status;
            await _repo.UpdateAsync(existing);
            return (true, "Attendance updated successfully.");
        }

        private static AttendanceDto ToDto(Attendance a) => new()
        {
            AttendanceId = a.AttendanceId,
            StudentId = a.StudentId,
            StudentName = a.Student?.FullName ?? string.Empty,
            CourseId = a.CourseId,
            CourseName = a.Course?.CourseName ?? string.Empty,
            Date = a.Date,
            Status = a.Status
        };
    }
}