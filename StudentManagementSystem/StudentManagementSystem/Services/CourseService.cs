using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;

        public CourseService(ICourseRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            var courses = await _repo.GetAllAsync();
            return courses.Select(ToDto);
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            var course = await _repo.GetByIdAsync(id);
            return course is null ? null : ToDto(course);
        }

        public async Task<(bool success, string message, int id)> AddAsync(CreateCourseDto dto)
        {
            var course = new Course
            {
                CourseName = dto.CourseName,
                CourseCode = dto.CourseCode.ToUpper(),
                Credits = dto.Credits,
                Description = dto.Description
            };

            var id = await _repo.AddAsync(course);
            return (true, "Course created successfully.", id);
        }

        public async Task<(bool success, string message)> UpdateAsync(int id, UpdateCourseDto dto)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course is null)
                return (false, "Course not found.");

            course.CourseName = dto.CourseName;
            course.CourseCode = dto.CourseCode.ToUpper();
            course.Credits = dto.Credits;
            course.Description = dto.Description;

            await _repo.UpdateAsync(course);
            return (true, "Course updated successfully.");
        }

        public async Task<(bool success, string message)> DeleteAsync(int id)
        {
            var result = await _repo.DeleteAsync(id);
            return result
                ? (true, "Course deleted successfully.")
                : (false, "Course not found.");
        }

        private static CourseDto ToDto(Course c) => new()
        {
            CourseId = c.CourseId,
            CourseName = c.CourseName,
            CourseCode = c.CourseCode,
            Credits = c.Credits,
            Description = c.Description,
            TotalEnrolled = c.Enrollments?.Count ?? 0
        };
    }
}