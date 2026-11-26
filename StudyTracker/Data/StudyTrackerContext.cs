using Microsoft.EntityFrameworkCore;
using StudyTracker.Models;

public class StudyTrackerContext(DbContextOptions<StudyTrackerContext> options) : DbContext(options)
{
    public DbSet<Todo> Todo { get; set; } = default!;
    public DbSet<Course> Courses { get; set; } = default!;
    public DbSet<StudySession> StudySessions { get; set; } = default!;
    public DbSet<AssesmentCategory> AssesmentCategories { get; set; } = default!;
    public DbSet<StudyReview> StudyReviews { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AssesmentCategory>().HasData(
            new AssesmentCategory { Id = 1, Name = "Assignment" },
            new AssesmentCategory { Id = 2, Name = "Quiz" },
            new AssesmentCategory { Id = 3, Name = "Mid" },
            new AssesmentCategory { Id = 4, Name = "Final" },
            new AssesmentCategory { Id = 5, Name = "Lab Assignment" },
            new AssesmentCategory { Id = 6, Name = "Lab Quiz" },
            new AssesmentCategory { Id = 7, Name = "Lab Mid" },
            new AssesmentCategory { Id = 8, Name = "Lab Final" }
        );

    }
}
