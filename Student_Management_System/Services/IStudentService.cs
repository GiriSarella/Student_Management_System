using Student_Management_System.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagement.Services
{
    public interface IStudentService
    {
        // Get all students
        Task<List<StudentDto>> GetAllAsync();

        // Get by Id
        Task<StudentDto?> GetStudentByIdAsync(Guid id);

        // Add new student
        Task<StudentDto> AddStudentAsync(AddStudentDto studentDto);

        // Update existing student
        Task<StudentDto?> UpdateStudentAsync(Guid id, UpdateStudentDto studentDto);

        // Delete student
        Task<StudentDto?> RemoveStudentByIdAsync(Guid id);

        // Get students by department
        Task<List<GetStudentsByDeptIdDto>> GetStudentsByDepartmentIdAsync(Guid departmentId);
    }
}
