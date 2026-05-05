using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sem2Week4.Data.Entities;
using System.Reflection.Emit;
using System.Security.Principal;

namespace Sem2Week4.Data
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Enrollment> Enrollment { get; set; }



        public DbSet<ModeuleInstructor> ModeuleInstructors { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Enrollment>()
                .HasKey(e => new { e.StudentId, e.CourseId });
            builder.Entity<ModeuleInstructor>()
               .HasKey(mi => new { mi.ModuleId, mi.InstructorId });

            base.OnModelCreating(builder);
            builder.Entity<User>().ToTable("Users");
            builder.Entity<IdentityRole<Guid>>().ToTable("Roles");

            SeedRoles(builder);
        }

        public void SeedRoles(ModelBuilder builder)
        {
            List<IdentityRole<Guid>> identityRoles = [
                new IdentityRole<Guid>{
                    Id = Guid.NewGuid(),
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                },
                new IdentityRole<Guid>{
                    Id = Guid.NewGuid(),
                    Name = "Student",
                    NormalizedName = "STUDENT",
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                },
                new IdentityRole<Guid>{
                    Id = Guid.NewGuid(),
                    Name = "Staff",
                    NormalizedName = "STAFF",
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                }

            ];

            builder.Entity<IdentityRole<Guid>>().HasData(identityRoles);
        }

    }
}
