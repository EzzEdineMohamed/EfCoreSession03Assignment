using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform.Entities;

namespace OnlineLearningPlatform.Data.Seed;

public static class ModelBuilderSeedExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Instructor>().HasData(
            new Instructor { Id = 1, FullName = "Ahmed Hassan", Email = "ahmed.hassan@learn.com", Bio = "Senior .NET developer and trainer.", JoinDate = new DateTime(2023, 1, 15) },
            new Instructor { Id = 2, FullName = "Mona Ali", Email = "mona.ali@learn.com", Bio = "Frontend engineer and UI designer.", JoinDate = new DateTime(2023, 6, 1) });

        // Programming -> Backend -> ASP.NET ,  Programming -> Frontend ,  Design (top-level)
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Programming", Description = "All programming courses" },
            new Category { Id = 2, Name = "Backend", Description = "Server-side development", ParentCategoryId = 1 },
            new Category { Id = 3, Name = "ASP.NET", Description = "ASP.NET Core and EF Core", ParentCategoryId = 2 },
            new Category { Id = 4, Name = "Frontend", Description = "Client-side development", ParentCategoryId = 1 },
            new Category { Id = 5, Name = "Design", Description = "UI / UX design" });

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "C# Fundamentals", Description = "Start programming with C#.", Price = 499.99m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2024, 1, 10), InstructorId = 1, CategoryId = 2 },
            new Course { Id = 2, Title = "ASP.NET Core Web API", Description = "Build REST APIs with ASP.NET Core.", Price = 899.00m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedDate = new DateTime(2024, 3, 5), InstructorId = 1, CategoryId = 3 },
            new Course { Id = 3, Title = "EF Core in Depth", Description = "Advanced Entity Framework Core.", Price = 1200.00m, Level = CourseLevel.Advanced, IsPublished = false, InstructorId = 1, CategoryId = 3 },
            new Course { Id = 4, Title = "React Basics", Description = "Components, props and state.", Price = 650.00m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2024, 2, 20), InstructorId = 2, CategoryId = 4 },
            new Course { Id = 5, Title = "UI/UX Principles", Description = "Design usable interfaces.", Price = 350.00m, Level = CourseLevel.Beginner, IsPublished = false, InstructorId = 2, CategoryId = 5 });

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FullName = "Omar Khaled", Email = "omar.khaled@mail.com", DateOfBirth = new DateTime(2001, 4, 12) },
            new Student { Id = 2, FullName = "Sara Mahmoud", Email = "sara.mahmoud@mail.com", DateOfBirth = new DateTime(2000, 9, 30) },
            new Student { Id = 3, FullName = "Youssef Adel", Email = "youssef.adel@mail.com", DateOfBirth = new DateTime(2002, 1, 5) });

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2024, 2, 1), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.50m },
            new Enrollment { StudentId = 2, CourseId = 1, EnrollmentDate = new DateTime(2024, 2, 3), Progress = 40, Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = 1, CourseId = 2, EnrollmentDate = new DateTime(2024, 4, 1), Progress = 60, Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = 3, CourseId = 2, EnrollmentDate = new DateTime(2024, 4, 2), Progress = 10, Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = 2, CourseId = 4, EnrollmentDate = new DateTime(2024, 3, 1), Progress = 25, Status = EnrollmentStatus.Dropped });
    }
}
