using Student_Management_System_UI.Models.Department;

namespace Student_Management_System_UI.Services
{
    public interface IDepartmentService
    {
        Task<DepartmentDto> AddDepartmentAsync(AddDepartmentDto departmentDto);

        // Read
        Task<DepartmentDto?> GetDepartmentByIdAsync(Guid id);
        Task<List<DepartmentDto>> GetAllDepartmentsAsync();

        // Update
        Task<DepartmentDto?> UpdateDepartmentAsync(Guid id, UpdateDepartmentDto departmentDto);

        // Delete
        Task<DepartmentDto?> DeleteDepartmentAsync(Guid id);
    }
}
