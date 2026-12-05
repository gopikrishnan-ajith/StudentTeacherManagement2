
using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentTeacher.API.Controllers;
using StudentTeacher.API.DTOs;
using StudentTeacher.API.Models;
using StudentTeacher.API.Repositories;
using Xunit;

namespace StudentTeacher.Tests.Controllers
{
    public class StudentControllerTests
    {
        private readonly Mock<IStudentRepository> _mockRepository;
        private readonly StudentController _controller;

        public StudentControllerTests()
        {
            _mockRepository = new Mock<IStudentRepository>();

            _controller = new StudentController(
                _mockRepository.Object
            );
        }

        [Fact]
        public async Task GetStudents_ReturnsAllStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student
                {
                    StudentId = 1,
                    Name = "Student One",
                    Email = "one@test.com",
                    Age = 21,
                    Department = "IT"
                },
                new Student
                {
                    StudentId = 2,
                    Name = "Student Two",
                    Email = "two@test.com",
                    Age = 22,
                    Department = "CSE"
                }
            };

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(students);

            // Act
            var result = await _controller.GetStudents();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(
                result.Result
            );

            var returnedStudents =
                Assert.IsAssignableFrom<IEnumerable<StudentDto>>(
                    okResult.Value
                );

            Assert.Equal(2, returnedStudents.Count());

            _mockRepository.Verify(
                r => r.GetAllAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task GetStudent_ValidId_ReturnsStudent()
        {
            // Arrange
            var student = new Student
            {
                StudentId = 1,
                Name = "Test Student",
                Email = "teststudent@test.com",
                Age = 21,
                Department = "IT"
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(student);

            // Act
            var result = await _controller.GetStudent(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(
                result.Result
            );

            var returnedStudent =
                Assert.IsType<StudentDto>(okResult.Value);

            Assert.Equal("Test Student", returnedStudent.Name);
            Assert.Equal(
                "teststudent@test.com",
                returnedStudent.Email
            );
        }

        [Fact]
        public async Task GetStudent_InvalidId_ReturnsNotFound()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Student?)null);

            // Act
            var result = await _controller.GetStudent(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateStudent_ValidData_ReturnsCreatedStudent()
        {
            // Arrange
            var dto = new CreateStudentDto
            {
                Name = "New Student",
                Email = "newstudent@test.com",
                Age = 20,
                Department = "IT"
            };

            _mockRepository
                .Setup(r => r.EmailExistsAsync(
                    dto.Email, null))
                .ReturnsAsync(false);

            _mockRepository
                .Setup(r => r.AddAsync(It.IsAny<Student>()))
                .Callback<Student>(s => s.StudentId = 1)
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.CreateStudent(dto);

            // Assert
            var createdResult =
                Assert.IsType<CreatedAtActionResult>(
                    result.Result
                );

            var returnedStudent =
                Assert.IsType<StudentDto>(createdResult.Value);

            Assert.Equal("New Student", returnedStudent.Name);
            Assert.Equal("newstudent@test.com", returnedStudent.Email);
            Assert.Equal(1, returnedStudent.StudentId);

            _mockRepository.Verify(
                r => r.AddAsync(It.IsAny<Student>()),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteStudent_InvalidId_ReturnsNotFound()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Student?)null);

            // Act
            var result = await _controller.DeleteStudent(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);

            _mockRepository.Verify(
                r => r.DeleteAsync(It.IsAny<Student>()),
                Times.Never
            );
        }
    }
}
