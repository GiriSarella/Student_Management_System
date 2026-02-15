using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Student_Management_System.DTO;
using Student_Management_System.Services;
using System;
using System.Threading.Tasks;

namespace Student_Management_System.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: api/departments
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            return Ok(departments); // Already DepartmentDto
        }

        // GET: api/departments/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);

            if (department == null)
                return NotFound();

            return Ok(department); // Already DepartmentDto
        }

        // POST: api/departments
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddDepartmentRequestDto addDepartmentDto)
        {
            if (addDepartmentDto == null)
                return BadRequest("Department data is required.");

            var createdDepartment = await _departmentService.AddDepartmentAsync(addDepartmentDto);

            return CreatedAtAction(nameof(GetById), new { id = createdDepartment.Id }, createdDepartment);
        }

        // PUT: api/departments/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDepartmentDto updateDepartmentDto)
        {
            if (updateDepartmentDto == null)
                return BadRequest("Department data is required.");

            var updatedDepartment = await _departmentService.UpdateDepartmentAsync(id, updateDepartmentDto);

            if (updatedDepartment == null)
                return NotFound();

            return Ok(updatedDepartment); // Already DepartmentDto
        }

        // DELETE: api/departments/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deletedDepartment = await _departmentService.DeleteDepartmentAsync(id);

            if (deletedDepartment == null)
                return NotFound();

            return Ok(deletedDepartment); // Already DepartmentDto
        }
    }
}
