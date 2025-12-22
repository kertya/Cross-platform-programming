using EduTrack.Web.Mvc.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EduTrack.Api; 

namespace EduTrack.Web.Mvc.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; } 
        public DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. Students (Directory 1)
            builder.Entity<Student>().HasData(
                new Student { StudentId = 1, FullName = "Yelyzaveta Kozii", Group = "IPZ-34", Speciality = "Software Engineering" },
                new Student { StudentId = 2, FullName = "Ivan Petrenko", Group = "IPZ-31", Speciality = "Computer Science" },
                new Student { StudentId = 3, FullName = "Anna Sydorenko", Group = "IPZ-34", Speciality = "Software Engineering" },
                new Student { StudentId = 4, FullName = "Yevhen Kovalenko", Group = "IPZ-32", Speciality = "Cyber Security" }
            );

            // 2. Subjects (Directory 2)
            builder.Entity<Subject>().HasData(
                new Subject { SubjectId = 1, Name = "Cross-platform Programming", Credits = 5 },
                new Subject { SubjectId = 2, Name = "Database Systems", Credits = 4 },
                new Subject { SubjectId = 3, Name = "Web Development", Credits = 3 }
            );

            // 3. Grades (Central Table)
            builder.Entity<Grade>().HasData(
                new Grade { GradeId = 1, StudentId = 1, SubjectId = 1, Score = 95, TypeOfControl = "Lab", Status = ControlStatus.Completed, IsPassed = true, DateCreated = new DateTime(2025, 12, 20) },
                new Grade { GradeId = 2, StudentId = 1, SubjectId = 2, Score = 90, TypeOfControl = "Exam", Status = ControlStatus.Completed, IsPassed = true, DateCreated = new DateTime(2025, 12, 21) },
                new Grade { GradeId = 3, StudentId = 2, SubjectId = 1, Score = 55, TypeOfControl = "Lab", Status = ControlStatus.InProgress, IsPassed = false, DateCreated = new DateTime(2025, 12, 22) },
                new Grade { GradeId = 4, StudentId = 3, SubjectId = 3, Score = 88, TypeOfControl = "Test", Status = ControlStatus.Completed, IsPassed = true, DateCreated = DateTime.Now }
            );
        }
    }
}