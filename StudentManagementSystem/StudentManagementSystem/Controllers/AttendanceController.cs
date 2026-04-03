using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;

        public AttendanceController(IAttendanceService service)
        {
            _service = service;
        }

        // GET /api/attendance/student/{studentId}
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            var records = await _service.GetByStudentIdAsync(studentId);
            return Ok(records);
        }

        // GET /api/attendance/course/{courseId}?date=2024-01-15
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetByCourseAndDate(int courseId, [FromQuery] DateTime date)
        {
            var records = await _service.GetByCourseAndDateAsync(courseId, date);
            return Ok(records);
        }

        // POST /api/attendance
        [HttpPost]
        public async Task<IActionResult> Mark([FromBody] CreateAttendanceDto dto)
        {
            var (success, message, id) = await _service.MarkAsync(dto);
            if (!success) return BadRequest(new { message });
            return Ok(new { id, message });
        }

        // PATCH /api/attendance/{id}
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] string status)
        {
            var (success, message) = await _service.UpdateAsync(id, status);
            if (!success) return NotFound(new { message });
            return Ok(new { message });
        }
    }
}