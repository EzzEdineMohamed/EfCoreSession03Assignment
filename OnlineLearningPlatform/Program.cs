using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform.Data;
using OnlineLearningPlatform.Entities;
using OnlineLearningPlatform.Services;
using static OnlineLearningPlatform.Services.PlatformOperations;

namespace OnlineLearningPlatform;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Online Learning Platform - EF Core";

        // Applies any pending migrations (InitialCreate + SeedData).
        // Same result as running "Update-Database" in the Package Manager Console.
        if (!EnsureDatabase())
            return;

        // ============================ CREATE ============================
        Section("CREATE");

        int? instructorId = null;
        Run("Add an instructor", () =>
            instructorId = AddInstructor("Hany Fawzy", "hany.fawzy@learn.com", "Database & EF Core specialist."));

        int? newCourseId = null;
        Run("Add a course", () =>
        {
            newCourseId = AddCourse("SQL Server for Developers", "Queries, indexes and performance.",
                                    750m, CourseLevel.Intermediate,
                                    instructorId ?? 1, categoryId: 3);

            Console.WriteLine("-- with an instructor that does not exist:");
            AddCourse("Ghost Course", null, 100m, CourseLevel.Beginner, instructorId: 9999, categoryId: 3);

            Console.WriteLine("-- with a category that does not exist:");
            AddCourse("Lost Course", null, 100m, CourseLevel.Beginner, instructorId: 1, categoryId: 9999);
        });

        List<int> studentIds = new();
        Run("Add several students (AddRange)", () => studentIds = AddStudents());

        int s1 = studentIds.ElementAtOrDefault(0);
        int s2 = studentIds.ElementAtOrDefault(1);
        int s3 = studentIds.ElementAtOrDefault(2);
        int courseToFill = newCourseId ?? 0;

        Run("Enroll a student", () =>
        {
            EnrollStudent(s1, 1);              // OK  (course 1 is published)
            EnrollStudent(s1, 1);              // refused: already enrolled
            EnrollStudent(s2, courseToFill);   // refused: new course not published yet
            EnrollStudent(9999, 1);            // refused: student does not exist
            EnrollStudent(s2, 9999);           // refused: course does not exist
        });

        // ============================= READ =============================
        Section("READ");

        Run("Find a course", () =>
        {
            FindCourseById(1);
            FindCourseById(9999);
            FindCourseByTitle("React Basics");
            FindCourseByTitle("Quantum Cooking");
        });

        Run("Filter courses by price", () => FilterCoursesByPrice(400m, 1000m));

        Run("Sub-categories", () =>
        {
            PrintSubCategories(1);   // Programming -> Backend, Frontend
            PrintSubCategories(2);   // Backend -> ASP.NET
            PrintSubCategories(99);  // does not exist
            Console.WriteLine();
            PrintTopLevelCategories();
        });

        Run("Course roster", () =>
        {
            PrintCourseRoster(1);
            PrintCourseRoster(9999);
        });

        // ============================ UPDATE ============================
        Section("UPDATE");

        Run("Change a price", () =>
        {
            ChangeCoursePrice(1, 549.99m);
            ChangeCoursePrice(9999, 10m);
        });

        Run("Update progress", () =>
        {
            UpdateProgress(s1, 1, 50);
            UpdateProgress(s1, 1, 100);     // -> Completed
            UpdateProgress(s1, 1, 150);     // rejected
            UpdateProgress(s1, 1, -5);      // rejected
            UpdateProgress(9999, 1, 30);    // not found
        });

        Run("Publish a course", () =>
        {
            PublishCourse(courseToFill);
            PublishCourse(courseToFill);    // already published
            PublishCourse(9999);            // not found

            Console.WriteLine("-- enrolling now that the course is published:");
            EnrollStudent(s2, courseToFill);
            EnrollStudent(s3, courseToFill);
        });

        // ============================ DELETE ============================
        Section("DELETE");

        Run("Unenroll", () =>
        {
            Unenroll(s1, 1);
            Unenroll(s1, 1);                // already removed -> not found
        });

        Run("Delete a category", () =>
        {
            Console.WriteLine("-- unsafe version (catches DbUpdateException):");
            DeleteCategoryUnsafe(1);        // 'Programming' has sub-categories

            Console.WriteLine();
            Console.WriteLine("-- safe version (checks first):");
            DeleteCategorySafe(1);          // refused, has sub-categories
            int tempId = AddTemporaryCategory(parentCategoryId: 5);
            DeleteCategorySafe(tempId);     // OK, a leaf with no courses
            DeleteCategorySafe(9999);       // not found
        });

        Run("Delete a course (with enrollments)", () => DeleteCourse(courseToFill));

        Console.WriteLine();
        Console.WriteLine("All operations finished. Press any key to exit...");
        Console.ReadKey();
    }

    // ------------------------------------------------------------------

    private static bool EnsureDatabase()
    {
        try
        {
            using var db = new AppDbContext();
            db.Database.Migrate();
            Console.WriteLine("Database is ready (migrations applied).");
            return true;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Could not connect to / create the database.");
            Console.WriteLine("Check the connection string in Data/AppDbContext.cs");
            Console.WriteLine($"Details: {ex.Message}");
            Console.ResetColor();
            return false;
        }
    }

    private static void Section(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('=', 60));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('=', 60));
        Console.ResetColor();
    }

    // Runs one operation, printing a header and catching anything unexpected
    // so a single failure never crashes the whole app.
    private static void Run(string title, Action operation)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"--- {title} ---");
        Console.ResetColor();

        try
        {
            operation();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Database error: {ex.InnerException?.Message ?? ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
