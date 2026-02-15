namespace Student_Management_System.DTO
{
    public class UpdateStudentDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public long ContactNo { get; set; }

        public string Email { get; set; }

        public Guid DepartmentId { get; set; }
    }
}
