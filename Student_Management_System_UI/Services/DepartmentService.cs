using System.Net.Http.Json;
using Student_Management_System_UI.Models.Department;

namespace Student_Management_System_UI.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly HttpClient _httpClient;

        public DepartmentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // Set the base URL for the API
            _httpClient.BaseAddress = new Uri("https://localhost:7203/"); // Your API port
        }

        // Add Department
        public async Task<DepartmentDto> AddDepartmentAsync(AddDepartmentDto departmentDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/departments", departmentDto);
            response.EnsureSuccessStatusCode();

            var createdDepartment = await response.Content.ReadFromJsonAsync<DepartmentDto>();
            return createdDepartment!;
        }

        // Get Department by Id
        public async Task<DepartmentDto?> GetDepartmentByIdAsync(Guid id)
        {
            var response = await _httpClient.GetAsync($"api/departments/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            var department = await response.Content.ReadFromJsonAsync<DepartmentDto>();
            return department;
        }

        // Get All Departments
        public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
        {
            var departments = await _httpClient.GetFromJsonAsync<List<DepartmentDto>>("api/departments");
            return departments ?? new List<DepartmentDto>();
        }

        // Update Department
        public async Task<DepartmentDto?> UpdateDepartmentAsync(Guid id, UpdateDepartmentDto departmentDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/departments/{id}", departmentDto);

            if (!response.IsSuccessStatusCode)
                return null;

            var updatedDepartment = await response.Content.ReadFromJsonAsync<DepartmentDto>();
            return updatedDepartment;
        }

        // Delete Department
        public async Task<DepartmentDto?> DeleteDepartmentAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"api/departments/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            var deletedDepartment = await response.Content.ReadFromJsonAsync<DepartmentDto>();
            return deletedDepartment;
        }
    }
}
