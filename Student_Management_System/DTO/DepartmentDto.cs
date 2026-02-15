using System.ComponentModel.DataAnnotations;

namespace Student_Management_System.DTO
{
    public class DepartmentDto
    {
        [Required]
        public Guid Id { get; set; }
      
        public object DeptName { get; internal set; }
        public object DeptHeadName { get; internal set; }
    }
}
