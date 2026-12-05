
using System.ComponentModel.DataAnnotations;

namespace StudentTeacher.API.DTOs
{
    public class RegisterDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        [RegularExpression("^(Student|Teacher)$")]
        public string Designation { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        public string? TeacherRegistrationCode { get; set; }
    }
}
