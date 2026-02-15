using AutoMapper;
using Student_Management_System.DTO;
using Student_Management_System.Models.Domain;
using System;

namespace Student_Management_System.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ================= STUDENT MAPPINGS =================
            // Student → StudentDto
            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.DeptName,
                           opt => opt.MapFrom(src => src.Department != null ? src.Department.DeptName : null));


            // (Optional) Student → UpdateStudentDto
            CreateMap<Student, UpdateStudentDto>();
            // Student -> StudentDto
            //CreateMap<Student, StudentDto>()
            //    .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Department != null ? src.Department.DeptName : null));

            // AddStudentDto -> Student
            CreateMap<AddStudentDto, Student>()
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(src => DateTime.UtcNow));

            // UpdateStudentDto -> Student
            CreateMap<UpdateStudentDto, Student>()
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Student -> GetStudentsByDeptIdDto
            CreateMap<Student, GetStudentsByDeptIdDto>()
                .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Department != null ? src.Department.DeptName : null));

            // ================= DEPARTMENT MAPPINGS =================
            // AddDepartmentDto -> Department
            CreateMap<AddDepartmentRequestDto, Department>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(src => DateTime.UtcNow));

            // UpdateDepartmentDto -> Department
            CreateMap<UpdateDepartmentDto, Department>()
                .ForMember(dest => dest.ModifiedOn, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Department -> DepartmentDto
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.DeptName))
                .ForMember(dest => dest.DeptHeadName, opt => opt.MapFrom(src => src.DeptHeadName));
        }
    }
}
