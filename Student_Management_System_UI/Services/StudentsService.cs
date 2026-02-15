using Microsoft.AspNetCore.Mvc.Rendering;
using Student_Management_System_UI.Models.Student;
using System.Net.Http;
using System.Net.Http.Json;

namespace Student_Management_System_UI.Services
{
    public class StudentsService : IStudentsService
    {
        private readonly HttpClient _httpClient;

        public StudentsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7203/api/students/");
        }

        // Get all students
        public async Task<List<StudentDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<StudentDto>>("")
                   ?? new List<StudentDto>();
        }

        // Get student by Id
        public async Task<StudentDto?> GetStudentByIdAsync(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<StudentDto>($"{id}");
        }

        // Add new student
        public async Task<StudentDto> AddStudentAsync(AddStudentDto studentDto)
        {
            var response = await _httpClient.PostAsJsonAsync("", studentDto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<StudentDto>();
        }

        // Update existing student
        public async Task<StudentDto?> UpdateStudentAsync(Guid id, UpdateStudentDto studentDto)
        {
            var response = await _httpClient.PutAsJsonAsync($"{id}", studentDto);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<StudentDto>();
        }

        // Delete student
        public async Task<StudentDto?> RemoveStudentByIdAsync(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<StudentDto>();
        }

        // Get students by department Id
        public async Task<List<StudentDto>> GetStudentsByDepartmentIdAsync(Guid departmentId)
        {
            var response = await _httpClient.GetFromJsonAsync<List<StudentDto>>($"ByDepartment/{departmentId}");
            return response ?? new List<StudentDto>();
        }
    }
}
