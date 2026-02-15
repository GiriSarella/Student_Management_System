using Student_Management_System.DTO;

namespace Student_Management_System.Services
{
    public interface IDepartmentService
    {
        // Create
        Task<DepartmentDto> AddDepartmentAsync(AddDepartmentRequestDto departmentDto);

        // Read
        Task<DepartmentDto?> GetDepartmentByIdAsync(Guid id);
        Task<List<DepartmentDto>> GetAllDepartmentsAsync();

        // Update
        Task<DepartmentDto?> UpdateDepartmentAsync(Guid id, UpdateDepartmentDto departmentDto);

        // Delete
        Task<DepartmentDto?> DeleteDepartmentAsync(Guid id);
    }
}
