using System.ComponentModel.DataAnnotations;

namespace Student_Management_System_UI.Models.Student
{
    public class AddStudentDto
    {
        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Contact No is required")]
        [Range(1000000000, 9999999999, ErrorMessage = "Enter a valid 10-digit number")]
        public long? ContactNo { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please select a department")]
        public Guid? DepartmentId { get; set; }
    }
}
