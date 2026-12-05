
using Microsoft.EntityFrameworkCore;
using StudentTeacher.API.Models;

namespace StudentTeacher.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure user email addresses are unique
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Ensure student email addresses are unique
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            // Configure User table
            modelBuilder.Entity<User>()
                .Property(u => u.Designation)
                .HasMaxLength(20)
                .IsRequired();

            // Configure Student table
            modelBuilder.Entity<Student>()
                .Property(s => s.Department)
                .HasMaxLength(100)
                .IsRequired();
        }
    }
}
