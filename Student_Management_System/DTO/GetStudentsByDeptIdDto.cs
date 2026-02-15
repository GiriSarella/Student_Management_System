using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Student_Management_System.DTO
{
    public class GetStudentsByDeptIdDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long ContactNo { get; set; }
        public string Email { get; set; }
        public string DeptName { get; set; }
    }
}
