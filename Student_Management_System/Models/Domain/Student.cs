using System.ComponentModel.DataAnnotations;

namespace Student_Management_System.Models.Domain
{
    public class Student
    {
        [Required]
        public Guid Id { get; set; }
        [Required, MaxLength(30)]
        public string FirstName { get; set; }

        [Required, MaxLength(30)]
        public string LastName { get; set; }
        public long ContactNo { get; set; }

        [DataType(DataType.EmailAddress)]
        [Required, MaxLength(20, ErrorMessage = "Email should be less than 20 characters")]
        public string Email { get; set; }
        //Navigation property
        [Required]
        public Department Department { get; set; }
        [Required]
        public Guid DepartmentId { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        


    }
}
