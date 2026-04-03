using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GradeController : ControllerBase
    {
        private readonly IGradeService _service;

        public GradeController(IGradeService service)
        {
            _service = service;
        }

        // GET /api/grade/student/{studentId}
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            var grades = await _service.GetByStudentIdAsync(studentId);
            return Ok(grades);
        }

        // GET /api/grade/course/{courseId}
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            var grades = await _service.GetByCourseIdAsync(courseId);
            return Ok(grades);
        }

        // POST /api/grade
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] CreateGradeDto dto)
        {
            var (success, message, id) = await _service.AddAsync(dto);
            if (!success) return BadRequest(new { message });
            return Ok(new { id, message });
        }

        // PUT /api/grade/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGradeDto dto)
        {
            var (success, message) = await _service.UpdateAsync(id, dto);
            if (!success) return NotFound(new { message });
            return Ok(new { message });
        }
    }
}