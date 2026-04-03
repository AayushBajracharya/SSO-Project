using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _service;

        public EnrollmentController(IEnrollmentService service)
        {
            _service = service;
        }

        // GET /api/enrollment/student/{studentId}
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            var enrollments = await _service.GetByStudentIdAsync(studentId);
            return Ok(enrollments);
        }

        // GET /api/enrollment/course/{courseId}
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            var enrollments = await _service.GetByCourseIdAsync(courseId);
            return Ok(enrollments);
        }

        // POST /api/enrollment
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Enroll([FromBody] CreateEnrollmentDto dto)
        {
            var (success, message, id) = await _service.EnrollAsync(dto);
            if (!success) return BadRequest(new { message });
            return Ok(new { id, message });
        }

        // DELETE /api/enrollment/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Unenroll(int id)
        {
            var (success, message) = await _service.UnenrollAsync(id);
            if (!success) return NotFound(new { message });
            return Ok(new { message });
        }
    }
}