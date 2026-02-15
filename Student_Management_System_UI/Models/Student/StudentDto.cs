using System.ComponentModel.DataAnnotations;

namespace Student_Management_System_UI.Models.Student
{
    public class StudentDto
    {
        [Required]
        public Guid Id { get; set; }
        [Required, MaxLength(30)]
        public string FirstName { get; set; }

        [Required, MaxLength(30)]
        public string LastName { get; set; }
        public long ContactNo { get; set; }


        public string Email { get; set; }

        public Guid DepartmentId { get; set; }
        public string DeptName { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
