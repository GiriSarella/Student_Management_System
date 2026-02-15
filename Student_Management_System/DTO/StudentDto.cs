using Student_Management_System.Models.Domain;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Student_Management_System.DTO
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

        public string DeptName { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }

    }
}
