using Microsoft.AspNetCore.Mvc.Rendering;
using Student_Management_System_UI.Models.Student;

namespace Student_Management_System_UI.Services
{
    public interface IStudentsService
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

        // Get students by department Id
        Task<List<StudentDto>> GetStudentsByDepartmentIdAsync(Guid departmentId);
    }
}
