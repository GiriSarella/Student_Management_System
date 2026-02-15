using System.ComponentModel.DataAnnotations;

namespace Student_Management_System_UI.Models.Department
{
    public class DepartmentDto
    {
        [Required]
        public Guid Id { get; set; }
        public string DeptName { get; set; }
        public string DeptHeadName { get; set; }
    }

}
