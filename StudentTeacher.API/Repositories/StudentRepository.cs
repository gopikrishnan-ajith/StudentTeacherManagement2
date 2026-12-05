
using Microsoft.EntityFrameworkCore;
using StudentTeacher.API.Data;
using StudentTeacher.API.Models;

namespace StudentTeacher.API.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        public async Task<bool> EmailExistsAsync(
            string email,
            int? excludeStudentId = null)
        {
            return await _context.Students.AnyAsync(s =>
                s.Email == email &&
                (!excludeStudentId.HasValue ||
                 s.StudentId != excludeStudentId.Value));
        }

        public async Task AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Student student)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}
