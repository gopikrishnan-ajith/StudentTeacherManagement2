
namespace StudentTeacher.API.DTOs
{
    public class StudentDto
    {
        public int StudentId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Department { get; set; } = string.Empty;
    }
}
