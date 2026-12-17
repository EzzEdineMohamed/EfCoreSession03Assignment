using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform.Data.Seed;
using OnlineLearningPlatform.Entities;

namespace OnlineLearningPlatform.Data;

public class AppDbContext : DbContext
{
    // LocalDB is installed with Visual Studio Community by default.
    // If you use SQL Server / SQL Express instead, change the Server part, e.g.
    //   Server=.;           or   Server=.\SQLEXPRESS;
    public const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=OnlineLearningPlatformDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public DbSet<Instructor> Instructors { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Enrollment> Enrollments { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> class in this project
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Seed data (added in its own migration: SeedData)
        modelBuilder.Seed();
    }
}
