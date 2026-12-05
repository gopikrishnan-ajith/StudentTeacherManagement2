
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using StudentTeacher.API.DTOs;
using StudentTeacher.API.Models;
using StudentTeacher.API.Repositories;

namespace StudentTeacher.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentController(IStudentRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            var students = await _repository.GetAllAsync();

            var result = students.Select(s => new StudentDto
            {
                StudentId = s.StudentId,
                Name = s.Name,
                Email = s.Email,
                Age = s.Age,
                Department = s.Department
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return NotFound(new { message = "Student not found." });

            var result = new StudentDto
            {
                StudentId = student.StudentId,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                Department = student.Department
            };

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public async Task<ActionResult<StudentDto>> CreateStudent(
            CreateStudentDto dto)
        {
            bool emailExists = await _repository.EmailExistsAsync(dto.Email);

            if (emailExists)
                return Conflict(new { message = "Email already exists." });

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                Department = dto.Department
            };

            await _repository.AddAsync(student);

            var result = new StudentDto
            {
                StudentId = student.StudentId,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                Department = student.Department
            };

            return CreatedAtAction(
                nameof(GetStudent),
                new { id = student.StudentId },
                result
            );
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(
            int id, UpdateStudentDto dto)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return NotFound(new { message = "Student not found." });

            bool emailExists = await _repository.EmailExistsAsync(
                dto.Email, id);

            if (emailExists)
                return Conflict(new { message = "Email already exists." });

            student.Name = dto.Name;
            student.Email = dto.Email;
            student.Age = dto.Age;
            student.Department = dto.Department;

            await _repository.UpdateAsync(student);

            return NoContent();
        }

        [Authorize(Roles = "Teacher")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return NotFound(new { message = "Student not found." });

            await _repository.DeleteAsync(student);

            return NoContent();
        }
    }
}
