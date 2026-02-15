using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Student_Management_System.Data;
using Student_Management_System.DTO;
using Student_Management_System.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace StudentManagement.Services
{
    public class StudentService : IStudentService
    {
        private readonly StudentDbContext _db;
        private readonly IMapper _mapper;

        public StudentService(StudentDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        // Get all students
        public async Task<List<StudentDto>> GetAllAsync()
        {
            var students = await _db.Students.Include(s => s.Department).ToListAsync();
            return _mapper.Map<List<StudentDto>>(students);
        }

        // Get student by Id
        public async Task<StudentDto?> GetStudentByIdAsync(Guid id)
        {
            var student = await _db.Students.Include(s => s.Department).FirstOrDefaultAsync(s => s.Id == id);
            return student == null ? null : _mapper.Map<StudentDto>(student);
        }

   // make sure this is included

public async Task<StudentDto> AddStudentAsync([FromForm] AddStudentDto studentDto)
    {
        if (studentDto == null)
            throw new ArgumentNullException(nameof(studentDto));

        // 1 Check if Department exists
        var departmentExists = await _db.Departments.AnyAsync(d => d.Id == studentDto.DepartmentId);
        if (!departmentExists)
            throw new ArgumentException($"Department with Id {studentDto.DepartmentId} does not exist.");

        //  Map DTO to entity
        var student = _mapper.Map<Student>(studentDto);

        //  Debug: show the mapped entity
        Console.WriteLine("[DEBUG] Mapped Student entity:");
        Console.WriteLine(JsonSerializer.Serialize(student, new JsonSerializerOptions
        {
            WriteIndented = true
        }));

        //  Debug: check DepartmentId specifically
        Console.WriteLine($"[DEBUG] student.DepartmentId = {student.DepartmentId}");

        //  Save to DB
        await _db.Students.AddAsync(student);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine("[ERROR] DbUpdateException: " + ex.InnerException?.Message);
            throw;
        }

        //  Fetch saved student with department info
        var savedStudent = await _db.Students
                                     .Include(s => s.Department)
                                     .FirstOrDefaultAsync(s => s.Id == student.Id);

        return _mapper.Map<StudentDto>(savedStudent);
    }


    // Update existing student
    public async Task<StudentDto?> UpdateStudentAsync(Guid id, UpdateStudentDto studentDto)
        {
            var existing = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (existing == null) return null;

            existing.FirstName = studentDto.FirstName;
            existing.LastName = studentDto.LastName;
            existing.ContactNo = studentDto.ContactNo;
            existing.Email = studentDto.Email;
            existing.DepartmentId = studentDto.DepartmentId;
            existing.ModifiedOn = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            // Reload with Department
            var updated = await _db.Students
                                   .Include(s => s.Department)
                                   .FirstOrDefaultAsync(s => s.Id == id);

            return _mapper.Map<StudentDto>(updated);
        }


        // Delete student by Id
        public async Task<StudentDto?> RemoveStudentByIdAsync(Guid id)
        {
            var student = await _db.Students.Include(s => s.Department).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return null;

            _db.Students.Remove(student);
            await _db.SaveChangesAsync();

            return _mapper.Map<StudentDto>(student);
        }

        // Get students by Department Id
        public async Task<List<GetStudentsByDeptIdDto>> GetStudentsByDepartmentIdAsync(Guid departmentId)
        {
            var students = await _db.Students.Include(s => s.Department)
                                             .Where(s => s.DepartmentId == departmentId)
                                             .ToListAsync();

            return _mapper.Map<List<GetStudentsByDeptIdDto>>(students);
        }
    }
}
