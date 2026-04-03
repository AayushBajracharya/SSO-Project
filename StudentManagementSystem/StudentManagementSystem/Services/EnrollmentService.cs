using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repo;
        private readonly IStudentRepository _studentRepo;
        private readonly ICourseRepository _courseRepo;

        public EnrollmentService(
            IEnrollmentRepository repo,
            IStudentRepository studentRepo,
            ICourseRepository courseRepo)
        {
            _repo = repo;
            _studentRepo = studentRepo;
            _courseRepo = courseRepo;
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByStudentIdAsync(int studentId)
        {
            var enrollments = await _repo.GetByStudentIdAsync(studentId);
            return enrollments.Select(ToDto);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByCourseIdAsync(int courseId)
        {
            var enrollments = await _repo.GetByCourseIdAsync(courseId);
            return enrollments.Select(ToDto);
        }

        public async Task<(bool success, string message, int id)> EnrollAsync(CreateEnrollmentDto dto)
        {
            var student = await _studentRepo.GetByIdAsync(dto.StudentId);
            if (student is null)
                return (false, "Student not found.", 0);

            var course = await _courseRepo.GetByIdAsync(dto.CourseId);
            if (course is null)
                return (false, "Course not found.", 0);

            var alreadyEnrolled = await _repo.ExistsAsync(dto.StudentId, dto.CourseId);
            if (alreadyEnrolled)
                return (false, "Student is already enrolled in this course.", 0);

            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                EnrolledAt = DateTime.UtcNow
            };

            var id = await _repo.AddAsync(enrollment);
            return (true, "Student enrolled successfully.", id);
        }

        public async Task<(bool success, string message)> UnenrollAsync(int enrollmentId)
        {
            var result = await _repo.DeleteAsync(enrollmentId);
            return result
                ? (true, "Student unenrolled successfully.")
                : (false, "Enrollment not found.");
        }

        private static EnrollmentDto ToDto(Enrollment e) => new()
        {
            EnrollmentId = e.EnrollmentId,
            StudentId = e.StudentId,
            StudentName = e.Student?.FullName ?? string.Empty,
            CourseId = e.CourseId,
            CourseName = e.Course?.CourseName ?? string.Empty,
            EnrolledAt = e.EnrolledAt
        };
    }
}