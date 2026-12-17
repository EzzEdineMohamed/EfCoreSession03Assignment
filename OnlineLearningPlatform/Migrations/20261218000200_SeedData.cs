using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineLearningPlatform.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { 1, "All programming courses", "Programming", null },
                    { 5, "UI / UX design", "Design", null }
                });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "Id", "Bio", "Email", "FullName", "JoinDate" },
                values: new object[,]
                {
                    { 1, "Senior .NET developer and trainer.", "ahmed.hassan@learn.com", "Ahmed Hassan", new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Frontend engineer and UI designer.", "mona.ali@learn.com", "Mona Ali", new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "DateOfBirth", "Email", "FullName" },
                values: new object[,]
                {
                    { 1, new DateTime(2001, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.khaled@mail.com", "Omar Khaled" },
                    { 2, new DateTime(2000, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "sara.mahmoud@mail.com", "Sara Mahmoud" },
                    { 3, new DateTime(2002, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "youssef.adel@mail.com", "Youssef Adel" }
                });

            // Children are inserted after their parents (self-referencing FK)
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { 2, "Server-side development", "Backend", 1 },
                    { 4, "Client-side development", "Frontend", 1 }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[] { 3, "ASP.NET Core and EF Core", "ASP.NET", 2 });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CategoryId", "Description", "InstructorId", "IsPublished", "Level", "Price", "PublishedDate", "Title" },
                values: new object[,]
                {
                    { 1, 2, "Start programming with C#.", 1, true, "Beginner", 499.99m, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "C# Fundamentals" },
                    { 2, 3, "Build REST APIs with ASP.NET Core.", 1, true, "Intermediate", 899.00m, new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ASP.NET Core Web API" },
                    { 3, 3, "Advanced Entity Framework Core.", 1, false, "Advanced", 1200.00m, null, "EF Core in Depth" },
                    { 4, 4, "Components, props and state.", 2, true, "Beginner", 650.00m, new DateTime(2024, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "React Basics" },
                    { 5, 5, "Design usable interfaces.", 2, false, "Beginner", 350.00m, null, "UI/UX Principles" }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "CourseId", "StudentId", "EnrollmentDate", "FinalGrade", "Progress", "Status" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 92.50m, 100, "Completed" },
                    { 1, 2, new DateTime(2024, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 40, "Active" },
                    { 2, 1, new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 60, "Active" },
                    { 2, 3, new DateTime(2024, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10, "Active" },
                    { 4, 2, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25, "Dropped" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "Enrollments", keyColumns: new[] { "CourseId", "StudentId" }, keyValues: new object[] { 1, 1 });
            migrationBuilder.DeleteData(table: "Enrollments", keyColumns: new[] { "CourseId", "StudentId" }, keyValues: new object[] { 1, 2 });
            migrationBuilder.DeleteData(table: "Enrollments", keyColumns: new[] { "CourseId", "StudentId" }, keyValues: new object[] { 2, 1 });
            migrationBuilder.DeleteData(table: "Enrollments", keyColumns: new[] { "CourseId", "StudentId" }, keyValues: new object[] { 2, 3 });
            migrationBuilder.DeleteData(table: "Enrollments", keyColumns: new[] { "CourseId", "StudentId" }, keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(table: "Courses", keyColumn: "Id", keyValues: new object[] { 1, 2, 3, 4, 5 });

            migrationBuilder.DeleteData(table: "Categories", keyColumn: "Id", keyValue: 3);
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "Id", keyValues: new object[] { 2, 4 });
            migrationBuilder.DeleteData(table: "Categories", keyColumn: "Id", keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(table: "Students", keyColumn: "Id", keyValues: new object[] { 1, 2, 3 });
            migrationBuilder.DeleteData(table: "Instructors", keyColumn: "Id", keyValues: new object[] { 1, 2 });
        }
    }
}
