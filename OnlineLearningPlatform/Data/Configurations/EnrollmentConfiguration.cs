using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLearningPlatform.Entities;

namespace OnlineLearningPlatform.Data.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        // Progress must be between 0 and 100 (also enforced by the database)
        builder.ToTable("Enrollments", t =>
            t.HasCheckConstraint("CK_Enrollments_Progress", "[Progress] BETWEEN 0 AND 100"));

        // Composite key => same student can't enroll in the same course twice
        builder.HasKey(e => new { e.StudentId, e.CourseId });

        builder.Property(e => e.EnrollmentDate).IsRequired();
        builder.Property(e => e.Progress).IsRequired();

        builder.Property(e => e.Status)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(e => e.FinalGrade).HasPrecision(5, 2);   // optional

        // Student (1) -> Enrollments (many)
        builder.HasOne(e => e.Student)
               .WithMany(s => s.Enrollments)
               .HasForeignKey(e => e.StudentId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

        // Course (1) -> Enrollments (many)
        // Cascade => deleting a course removes its enrollments
        builder.HasOne(e => e.Course)
               .WithMany(c => c.Enrollments)
               .HasForeignKey(e => e.CourseId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);
    }
}
