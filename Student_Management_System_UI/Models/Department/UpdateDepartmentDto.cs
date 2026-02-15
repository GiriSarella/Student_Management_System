using System.ComponentModel.DataAnnotations;

namespace Student_Management_System_UI.Models.Department
{
    public class UpdateDepartmentDto
    {
        [Required]
        [MaxLength(20)]
        public string DeptName { get; set; }
        public string DeptHeadName { get; set; }
    }
}
