
using System.ComponentModel.DataAnnotations;

namespace StudentTeacher.API.DTOs
{
    public class UpdateStudentDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Age { get; set; }

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;
    }
}
