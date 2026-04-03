using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var students = await _repo.GetAllAsync();
            return students.Select(ToDto);
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student = await _repo.GetByIdAsync(id);
            return student is null ? null : ToDto(student);
        }

        public async Task<(bool success, string message, int id)> AddAsync(CreateStudentDto dto, int userId)
        {
            var existing = await _repo.GetByEmailAsync(dto.Email);
            if (existing is not null)
                return (false, "A student with this email already exists.", 0);

            var student = new Student
            {
                UserId = userId,
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                EnrolledAt = DateTime.UtcNow,
                IsActive = true
            };

            var id = await _repo.AddAsync(student);
            return (true, "Student registered successfully.", id);
        }

        public async Task<(bool success, string message)> UpdateAsync(int id, UpdateStudentDto dto)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student is null)
                return (false, "Student not found.");

            student.FullName = dto.FullName;
            student.Email = dto.Email;
            student.Phone = dto.Phone;
            student.Address = dto.Address;

            await _repo.UpdateAsync(student);
            return (true, "Student updated successfully.");
        }

        public async Task<(bool success, string message)> DeleteAsync(int id)
        {
            var result = await _repo.DeleteAsync(id);
            return result
                ? (true, "Student deactivated successfully.")
                : (false, "Student not found.");
        }

        // ─── Mapper ───────────────────────────────────────────────────────────
        private static StudentDto ToDto(Student s) => new()
        {
            StudentId = s.StudentId,
            FullName = s.FullName,
            Email = s.Email,
            Phone = s.Phone,
            Address = s.Address,
            EnrolledAt = s.EnrolledAt,
            EnrolledCourses = s.Enrollments?
                                .Select(e => e.Course?.CourseName ?? string.Empty)
                                .ToList() ?? []
        };
    }
}