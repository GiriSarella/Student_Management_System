using System.ComponentModel.DataAnnotations;

namespace Student_Management_System.DTO
{
    public class UpdateDepartmentDto
    {
        [Required]
        public string DeptName { get; set; }   
        public string DeptHeadName { get; set; }
    }
}
