using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Services.Interfaces;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        // GET /api/student
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAllAsync();
            return Ok(students);
        }

        // GET /api/student/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);
            if (student is null) return NotFound(new { message = "Student not found." });
            return Ok(student);
        }

        // POST /api/student
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateStudentDto dto)
        {
            // Read UserId from JWT sub claim — never from request body
            var userIdClaim = User.FindFirst("sub")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid token." });

            var (success, message, id) = await _service.AddAsync(dto, userId);
            if (!success) return Conflict(new { message });

            return CreatedAtAction(nameof(GetById), new { id }, new { id, message });
        }

        // PUT /api/student/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto dto)
        {
            var (success, message) = await _service.UpdateAsync(id, dto);
            if (!success) return NotFound(new { message });
            return Ok(new { message });
        }

        // DELETE /api/student/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await _service.DeleteAsync(id);
            if (!success) return NotFound(new { message });
            return Ok(new { message });
        }
    }
}