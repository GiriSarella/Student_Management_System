using System;
using System.ComponentModel.DataAnnotations;

namespace Student_Management_System_UI.Models.Student
{
    public class UpdateStudentDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required, MaxLength(30)]
        public string FirstName { get; set; }

        [Required, MaxLength(30)]
        public string LastName { get; set; }

        [Required]
        public long ContactNo { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public Guid DepartmentId { get; set; }
    }
}
