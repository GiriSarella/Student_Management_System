using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Student_Management_System.Data;
using Student_Management_System.DTO;
using Student_Management_System.Models.Domain;

namespace Student_Management_System.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly StudentDbContext _db;
        private readonly IMapper _mapper;

        public DepartmentService(StudentDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        //  Create Department
        public async Task<DepartmentDto> AddDepartmentAsync(AddDepartmentRequestDto departmentDto)
        {
            var department = _mapper.Map<Department>(departmentDto);

            await _db.Departments.AddAsync(department);
            await _db.SaveChangesAsync();

            return _mapper.Map<DepartmentDto>(department);
        }

        //  Get by Id
        public async Task<DepartmentDto?> GetDepartmentByIdAsync(Guid id)
        {
            var department = await _db.Departments
                                      .Include(d => d.Students)
                                      .FirstOrDefaultAsync(x => x.Id == id);

            return department == null ? null : _mapper.Map<DepartmentDto>(department);
        }

        //  Get all
        public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
        {
            var departments = await _db.Departments.ToListAsync();
            return _mapper.Map<List<DepartmentDto>>(departments);
        }

        //  Update Department
        public async Task<DepartmentDto?> UpdateDepartmentAsync(Guid id, UpdateDepartmentDto departmentDto)
        {
            var existingDepartment = await _db.Departments.FirstOrDefaultAsync(x => x.Id == id);
            if (existingDepartment == null)
                return null;

            existingDepartment.DeptName = departmentDto.DeptName;
            existingDepartment.DeptHeadName = departmentDto.DeptHeadName;
            existingDepartment.ModifiedOn = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return _mapper.Map<DepartmentDto>(existingDepartment);
        }

        //  Delete Department
        public async Task<DepartmentDto?> DeleteDepartmentAsync(Guid id)
        {
            var department = await _db.Departments.FirstOrDefaultAsync(x => x.Id == id);
            if (department == null)
                return null;

            _db.Departments.Remove(department);
            await _db.SaveChangesAsync();

            return _mapper.Map<DepartmentDto>(department);
        }
    }
}
