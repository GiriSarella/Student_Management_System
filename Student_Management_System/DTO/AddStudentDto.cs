using System.ComponentModel.DataAnnotations;

namespace Student_Management_System.DTO
{
    public class AddStudentDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public long ContactNo { get; set; }

        public string Email { get; set; }

        [Required]
        public Guid DepartmentId { get; set; }
    }
}
