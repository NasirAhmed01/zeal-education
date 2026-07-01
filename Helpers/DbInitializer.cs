using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Data;
using ZealEducationManager.Models;

namespace ZealEducationManager.Helpers
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if we already have users
            if (context.Users.Any())
            {
                return; // DB has been seeded
            }

            // Create Admin User
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@zeal.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "Admin",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            // Create Student User
            var studentUser = new User
            {
                Username = "student",
                Email = "student@zeal.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                Role = "Student",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            context.Users.AddRange(adminUser, studentUser);
            context.SaveChanges();

            // Seed Courses
            var courses = new[]
            {
                new Course
                {
                    CourseCode = "CS101",
                    CourseName = "C# Programming",
                    Description = "Complete C# programming from basics to advanced",
                    DurationMonths = 3,
                    CourseFees = 15000m,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now
                },
                new Course
                {
                    CourseCode = "WD101",
                    CourseName = "Web Development",
                    Description = "Full Stack Web Development with ASP.NET",
                    DurationMonths = 6,
                    CourseFees = 30000m,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now
                },
                new Course
                {
                    CourseCode = "PY101",
                    CourseName = "Python Programming",
                    Description = "Python programming for beginners",
                    DurationMonths = 3,
                    CourseFees = 12000m,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now
                },
                new Course
                {
                    CourseCode = "DS101",
                    CourseName = "Data Science",
                    Description = "Introduction to Data Science and Machine Learning",
                    DurationMonths = 6,
                    CourseFees = 35000m,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now
                }
            };

            context.Courses.AddRange(courses);
            context.SaveChanges();
        }
    }
}
