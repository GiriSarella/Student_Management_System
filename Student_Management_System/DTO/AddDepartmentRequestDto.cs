using System.ComponentModel.DataAnnotations;

namespace Student_Management_System.DTO
{
    public class AddDepartmentRequestDto
    {
        [Required, MaxLength(20, ErrorMessage = "Department Name should be less than 20 letters")]
        public string DeptName { get; set; }
        [Required]
        public string DeptHeadName { get; set; }
    }
}
