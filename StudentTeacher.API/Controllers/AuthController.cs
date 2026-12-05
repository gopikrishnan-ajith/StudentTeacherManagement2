
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentTeacher.API.Data;
using StudentTeacher.API.DTOs;
using StudentTeacher.API.Models;

namespace StudentTeacher.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            string email = dto.Email.Trim().ToLowerInvariant();
            string role = dto.Designation.Trim();

            if (role != "Student" && role != "Teacher")
                return BadRequest(new { message = "Invalid designation." });

            bool emailExists = await _context.Users
                .AnyAsync(u => u.Email == email);

            if (emailExists)
                return Conflict(new { message = "Email already registered." });

            // Teacher registration requires a private registration code
            if (role == "Teacher")
            {
                string? teacherCode =
                    _configuration["Jwt:TeacherRegistrationCode"];

                if (string.IsNullOrWhiteSpace(teacherCode) ||
                    string.IsNullOrEmpty(dto.TeacherRegistrationCode) ||
                    !System.Security.Cryptography.CryptographicOperations
                        .FixedTimeEquals(
                            Encoding.UTF8.GetBytes(teacherCode),
                            Encoding.UTF8.GetBytes(dto.TeacherRegistrationCode)))
                {
                    return Forbid();
                }
            }

            var user = new User
            {
                Name = dto.Name.Trim(),
                DOB = dto.DOB,
                Designation = role,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                message = "Account registered successfully."
            });
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            string email = dto.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            string? jwtKey = _configuration["Jwt:Key"];
            string? issuer = _configuration["Jwt:Issuer"];
            string? audience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(jwtKey) ||
                string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                return StatusCode(500, new
                {
                    message = "Authentication configuration is incomplete."
                });
            }

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Designation),
                new Claim(JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(30);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials
            );

            string tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new AuthResponseDto
            {
                Token = tokenString,
                Name = user.Name,
                Email = user.Email,
                Role = user.Designation,
                ExpiresAtUtc = expires
            });
        }
    }
}
