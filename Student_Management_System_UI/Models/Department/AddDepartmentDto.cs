using System.ComponentModel.DataAnnotations;

namespace Student_Management_System_UI.Models.Department
{
    public class AddDepartmentDto
    {
        [Required, MaxLength(20, ErrorMessage = "Department Name should be less than 20 letters")]
        public string DeptName { get; set; }
        [Required]
        public string DeptHeadName { get; set; }
    }
}
