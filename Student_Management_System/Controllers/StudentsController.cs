using Microsoft.AspNetCore.Mvc;
using Student_Management_System.DTO;
using StudentManagement.Services;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;

namespace StudentManagement.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            _logger.LogInformation("GetAllStudents action invoked");
            var students = await _studentService.GetAllAsync();
            _logger.LogInformation($"Finished GetAllStudents request: {JsonSerializer.Serialize(students)}");
            return Ok(students); // Already StudentDto
        }

        // GET: api/Students/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetStudentById(Guid id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null) return NotFound();
            return Ok(student); // Already StudentDto
        }

        // POST: api/Students
        [HttpPost]
        public async Task<IActionResult> AddStudent([FromBody] AddStudentDto addStudentDto)
        {
            if (addStudentDto == null)
                return BadRequest("Student data is required.");

            // Server-side validation
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdStudent = await _studentService.AddStudentAsync(addStudentDto);
                return CreatedAtAction(nameof(GetStudentById), new { id = createdStudent.Id }, createdStudent);
            }
            catch (ArgumentException ex)
            {
                // Catch department not found or other argument issues
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                // Catch all unexpected errors
                // Ideally log ex.Message somewhere
                return StatusCode(500, "An error occurred while creating the student.");
            }
        }


        // DELETE: api/Students/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            var deletedStudent = await _studentService.RemoveStudentByIdAsync(id);
            if (deletedStudent == null) return NotFound();
            return Ok(deletedStudent); // Already StudentDto
        }

        // GET: api/Students/ByDepartment/{departmentId}
        [HttpGet("ByDepartment/{departmentId}")]
        public async Task<IActionResult> GetStudentsByDepartment(Guid departmentId)
        {
            var students = await _studentService.GetStudentsByDepartmentIdAsync(departmentId);
            return Ok(students); // Already GetStudentsByDeptIdDto
        }

        // PUT: api/Students/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateStudent(Guid id, [FromBody] UpdateStudentDto studentDto)
        {
            if (studentDto == null) return BadRequest("Student data is required.");

            var updatedStudent = await _studentService.UpdateStudentAsync(id, studentDto);
            if (updatedStudent == null) return NotFound($"Student with ID {id} not found.");

            return Ok(updatedStudent); // Already StudentDto
        }
    }
}
