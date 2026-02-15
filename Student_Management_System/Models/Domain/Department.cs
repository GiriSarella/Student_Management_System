using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Student_Management_System.Models.Domain
{
    public class Department
    {
        [Required]
        public Guid Id { get; set; }
        [Required,MaxLength(20,ErrorMessage ="Department Name should be less than 20 letters")]
        public string DeptName { get; set; }
        [Required]
        public string DeptHeadName { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }

        // Navigation property - One department has many students
        [JsonIgnore]
        public ICollection<Student> Students { get; set; }


    }
}
