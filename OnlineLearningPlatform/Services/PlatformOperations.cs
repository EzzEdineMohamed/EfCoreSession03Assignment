using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform.Data;
using OnlineLearningPlatform.Entities;

namespace OnlineLearningPlatform.Services;

// Every operation uses its own short-lived DbContext,
// works with foreign-key properties and queries the DbSets directly (no Include / lazy loading).
public static class PlatformOperations
{
    // =====================================================================
    //                                CREATE
    // =====================================================================

    public static int? AddInstructor(string fullName, string email, string? bio)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Instructor name and email are required.");
            return null;
        }

        using var db = new AppDbContext();

        var instructor = new Instructor
        {
            FullName = fullName,
            Email = email,
            Bio = bio,
            JoinDate = DateTime.Now
        };

        db.Instructors.Add(instructor);
        db.SaveChanges();

        Console.WriteLine($"Instructor '{instructor.FullName}' added. Generated Id = {instructor.Id}");
        return instructor.Id;
    }

    public static int? AddCourse(string title, string? description, decimal price,
                                 CourseLevel level, int instructorId, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Course title is required.");
            return null;
        }
        if (price < 0)
        {
            Console.WriteLine("Price can not be negative.");
            return null;
        }

        using var db = new AppDbContext();

        bool instructorExists = db.Instructors.Any(i => i.Id == instructorId);
        bool categoryExists = db.Categories.Any(c => c.Id == categoryId);

        if (!instructorExists || !categoryExists)
        {
            if (!instructorExists) Console.WriteLine($"Course not added: instructor #{instructorId} does not exist.");
            if (!categoryExists) Console.WriteLine($"Course not added: category #{categoryId} does not exist.");
            return null;
        }

        var course = new Course
        {
            Title = title,
            Description = description,
            Price = price,
            Level = level,
            IsPublished = false,          // new courses start unpublished
            PublishedDate = null,
            InstructorId = instructorId,  // FK property, no navigation needed
            CategoryId = categoryId
        };

        db.Courses.Add(course);
        db.SaveChanges();

        Console.WriteLine($"Course '{course.Title}' added. Generated Id = {course.Id}");
        return course.Id;
    }

    public static List<int> AddStudents()
    {
        using var db = new AppDbContext();

        var students = new List<Student>
        {
            new() { FullName = "Nour Ibrahim",  Email = "nour.ibrahim@mail.com",  DateOfBirth = new DateTime(2003, 5, 18) },
            new() { FullName = "Karim Samir",   Email = "karim.samir@mail.com",   DateOfBirth = new DateTime(1999, 11, 2) },
            new() { FullName = "Laila Mostafa", Email = "laila.mostafa@mail.com", DateOfBirth = new DateTime(2002, 7, 25) }
        };

        db.Students.AddRange(students);   // one AddRange
        db.SaveChanges();                 // one SaveChanges

        foreach (var s in students)
            Console.WriteLine($"Student '{s.FullName}' added. Generated Id = {s.Id}");

        return students.Select(s => s.Id).ToList();
    }

    public static bool EnrollStudent(int studentId, int courseId)
    {
        using var db = new AppDbContext();

        string? studentName = db.Students
            .Where(s => s.Id == studentId)
            .Select(s => s.FullName)
            .FirstOrDefault();

        if (studentName is null)
        {
            Console.WriteLine($"Enrollment refused: student #{studentId} does not exist.");
            return false;
        }

        var course = db.Courses
            .Where(c => c.Id == courseId)
            .Select(c => new { c.Title, c.IsPublished })
            .FirstOrDefault();

        if (course is null)
        {
            Console.WriteLine($"Enrollment refused: course #{courseId} does not exist.");
            return false;
        }

        if (!course.IsPublished)
        {
            Console.WriteLine($"Enrollment refused: course '{course.Title}' is not published yet.");
            return false;
        }

        bool alreadyEnrolled = db.Enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId);
        if (alreadyEnrolled)
        {
            Console.WriteLine($"Enrollment refused: {studentName} is already enrolled in '{course.Title}'.");
            return false;
        }

        db.Enrollments.Add(new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.Now,
            Progress = 0,
            Status = EnrollmentStatus.Active,
            FinalGrade = null
        });
        db.SaveChanges();

        Console.WriteLine($"{studentName} enrolled in '{course.Title}' successfully.");
        return true;
    }

    // =====================================================================
    //                                 READ
    // =====================================================================

    public static void FindCourseById(int courseId)
    {
        using var db = new AppDbContext();

        Course? course = db.Courses.Find(courseId);

        if (course is null)
            Console.WriteLine($"Find({courseId}): not found");
        else
            Console.WriteLine($"Find({courseId}): {FormatCourse(course)}");
    }

    public static void FindCourseByTitle(string title)
    {
        using var db = new AppDbContext();

        Course? course = db.Courses.FirstOrDefault(c => c.Title == title);

        if (course is null)
            Console.WriteLine($"FirstOrDefault(\"{title}\"): not found");
        else
            Console.WriteLine($"FirstOrDefault(\"{title}\"): {FormatCourse(course)}");
    }

    public static void FilterCoursesByPrice(decimal minPrice, decimal maxPrice)
    {
        if (minPrice > maxPrice)
        {
            Console.WriteLine("Invalid range: minimum price is greater than maximum price.");
            return;
        }

        using var db = new AppDbContext();

        var courses = db.Courses
            .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
            .OrderByDescending(c => c.Price)
            .Select(c => new { c.Title, c.Level, c.Price })
            .ToList();

        Console.WriteLine($"Courses priced between {minPrice:0.00} and {maxPrice:0.00}:");
        if (courses.Count == 0)
        {
            Console.WriteLine("  (none)");
            return;
        }

        Console.WriteLine($"  {"Title",-30} {"Level",-14} {"Price",10}");
        foreach (var c in courses)
            Console.WriteLine($"  {c.Title,-30} {c.Level,-14} {c.Price,10:0.00}");
    }

    public static void PrintSubCategories(int parentCategoryId)
    {
        using var db = new AppDbContext();

        string? parentName = db.Categories
            .Where(c => c.Id == parentCategoryId)
            .Select(c => c.Name)
            .FirstOrDefault();

        if (parentName is null)
        {
            Console.WriteLine($"Category #{parentCategoryId} does not exist.");
            return;
        }

        var subs = db.Categories
            .Where(c => c.ParentCategoryId == parentCategoryId)
            .Select(c => new { c.Id, c.Name })
            .ToList();

        Console.WriteLine($"Direct sub-categories of '{parentName}':");
        if (subs.Count == 0) Console.WriteLine("  (none)");
        foreach (var s in subs)
            Console.WriteLine($"  [{s.Id}] {s.Name}");
    }

    public static void PrintTopLevelCategories()
    {
        using var db = new AppDbContext();

        var topLevel = db.Categories
            .Where(c => c.ParentCategoryId == null)
            .Select(c => new { c.Id, c.Name })
            .ToList();

        Console.WriteLine("Top-level categories:");
        foreach (var c in topLevel)
            Console.WriteLine($"  [{c.Id}] {c.Name}");
    }

    public static void PrintCourseRoster(int courseId)
    {
        using var db = new AppDbContext();

        string? title = db.Courses
            .Where(c => c.Id == courseId)
            .Select(c => c.Title)
            .FirstOrDefault();

        if (title is null)
        {
            Console.WriteLine($"Course #{courseId} does not exist.");
            return;
        }

        // 1) Student Ids from the enrollments (no join)
        List<int> studentIds = db.Enrollments
            .Where(e => e.CourseId == courseId)
            .Select(e => e.StudentId)
            .ToList();

        // 2) Students whose Id is in that list (translated to SQL IN (...))
        List<string> names = db.Students
            .Where(s => studentIds.Contains(s.Id))
            .OrderBy(s => s.FullName)
            .Select(s => s.FullName)
            .ToList();

        Console.WriteLine($"'{title}' has {studentIds.Count} enrolled student(s):");
        foreach (var name in names)
            Console.WriteLine($"  - {name}");
    }

    // =====================================================================
    //                                UPDATE
    // =====================================================================

    public static void ChangeCoursePrice(int courseId, decimal newPrice)
    {
        if (newPrice < 0)
        {
            Console.WriteLine("Price can not be negative.");
            return;
        }

        using var db = new AppDbContext();

        Course? course = db.Courses.Find(courseId);
        if (course is null)
        {
            Console.WriteLine($"Course #{courseId} not found.");
            return;
        }

        decimal oldPrice = course.Price;
        course.Price = newPrice;          // tracked entity -> change detected
        db.SaveChanges();

        Console.WriteLine($"'{course.Title}' price changed from {oldPrice:0.00} to {course.Price:0.00}");
    }

    public static void UpdateProgress(int studentId, int courseId, int newProgress)
    {
        if (newProgress < 0 || newProgress > 100)
        {
            Console.WriteLine($"Rejected: progress {newProgress} is outside 0 - 100.");
            return;
        }

        using var db = new AppDbContext();

        // Find by composite key -> values in the same order as HasKey(StudentId, CourseId)
        Enrollment? enrollment = db.Enrollments.Find(studentId, courseId);
        if (enrollment is null)
        {
            Console.WriteLine($"Enrollment (Student #{studentId}, Course #{courseId}) not found.");
            return;
        }

        enrollment.Progress = newProgress;

        if (newProgress == 100)
            enrollment.Status = EnrollmentStatus.Completed;
        else if (enrollment.Status == EnrollmentStatus.Completed)
            enrollment.Status = EnrollmentStatus.Active;   // no longer complete

        db.SaveChanges();

        Console.WriteLine($"Enrollment (Student #{studentId}, Course #{courseId}): progress = {enrollment.Progress}%, status = {enrollment.Status}");
    }

    public static void PublishCourse(int courseId)
    {
        using var db = new AppDbContext();

        Course? course = db.Courses.Find(courseId);
        if (course is null)
        {
            Console.WriteLine($"Course #{courseId} not found.");
            return;
        }

        if (course.IsPublished)
        {
            Console.WriteLine($"'{course.Title}' is already published (since {course.PublishedDate:yyyy-MM-dd}).");
            return;
        }

        course.IsPublished = true;
        course.PublishedDate = DateTime.Now;
        db.SaveChanges();

        Console.WriteLine($"'{course.Title}' is now published on {course.PublishedDate:yyyy-MM-dd HH:mm}.");
    }

    // =====================================================================
    //                                DELETE
    // =====================================================================

    public static void Unenroll(int studentId, int courseId)
    {
        using var db = new AppDbContext();

        Enrollment? enrollment = db.Enrollments.Find(studentId, courseId);
        if (enrollment is null)
        {
            Console.WriteLine($"Enrollment (Student #{studentId}, Course #{courseId}) not found.");
            return;
        }

        db.Enrollments.Remove(enrollment);
        db.SaveChanges();

        Console.WriteLine($"Student #{studentId} was unenrolled from course #{courseId}.");
    }

    // Tries to delete directly and lets the database refuse it
    public static void DeleteCategoryUnsafe(int categoryId)
    {
        using var db = new AppDbContext();

        Category? category = db.Categories.Find(categoryId);
        if (category is null)
        {
            Console.WriteLine($"Category #{categoryId} not found.");
            return;
        }

        try
        {
            db.Categories.Remove(category);
            db.SaveChanges();
            Console.WriteLine($"Category '{category.Name}' deleted.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Could not delete category '{category.Name}'.");
            Console.WriteLine($"DbUpdateException: {ex.Message}");
            if (ex.InnerException is not null)
                Console.WriteLine($"Inner exception : {ex.InnerException.Message}");
        }
    }

    // Checks first, so no exception is ever thrown
    public static void DeleteCategorySafe(int categoryId)
    {
        using var db = new AppDbContext();

        Category? category = db.Categories.Find(categoryId);
        if (category is null)
        {
            Console.WriteLine($"Category #{categoryId} not found.");
            return;
        }

        int subCount = db.Categories.Count(c => c.ParentCategoryId == categoryId);
        if (subCount > 0)
        {
            Console.WriteLine($"Can't delete '{category.Name}': it still has {subCount} sub-categor{(subCount == 1 ? "y" : "ies")}.");
            return;
        }

        int courseCount = db.Courses.Count(c => c.CategoryId == categoryId);
        if (courseCount > 0)
        {
            Console.WriteLine($"Can't delete '{category.Name}': {courseCount} course(s) still belong to it.");
            return;
        }

        db.Categories.Remove(category);
        db.SaveChanges();
        Console.WriteLine($"Category '{category.Name}' deleted safely.");
    }

    // Helper used to show a successful safe delete
    public static int AddTemporaryCategory(int? parentCategoryId)
    {
        using var db = new AppDbContext();

        var category = new Category
        {
            Name = "Temporary Category",
            Description = "Created only to demonstrate a safe delete",
            ParentCategoryId = parentCategoryId
        };

        db.Categories.Add(category);
        db.SaveChanges();

        Console.WriteLine($"Temporary category added. Generated Id = {category.Id}");
        return category.Id;
    }

    public static void DeleteCourse(int courseId)
    {
        using var db = new AppDbContext();

        Course? course = db.Courses.Find(courseId);
        if (course is null)
        {
            Console.WriteLine($"Course #{courseId} not found.");
            return;
        }

        int before = db.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments of '{course.Title}' before delete: {before}");

        db.Courses.Remove(course);
        db.SaveChanges();

        // WHY were the enrollments removed?
        // The Enrollment -> Course relationship is configured with OnDelete(DeleteBehavior.Cascade),
        // so the migration created the foreign key FK_Enrollments_Courses_CourseId with ON DELETE CASCADE.
        // The enrollments were never loaded into this DbContext; EF only sent "DELETE FROM Courses ...",
        // and SQL Server itself deleted every enrollment row that pointed to that course.
        int after = db.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Course '{course.Title}' deleted.");
        Console.WriteLine($"Enrollments of that course after delete: {after}");
    }

    // ---------------------------------------------------------------------

    private static string FormatCourse(Course c) =>
        $"[{c.Id}] {c.Title} | {c.Level} | {c.Price:0.00} | " +
        (c.IsPublished ? $"Published {c.PublishedDate:yyyy-MM-dd}" : "Not published");
}
