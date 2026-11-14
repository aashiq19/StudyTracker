using Microsoft.EntityFrameworkCore;

public class StudyTrackerContext(DbContextOptions<StudyTrackerContext> options) : DbContext(options)
{
    public DbSet<StudyTracker.Models.Todo> Todo { get; set; } = default!;
    public DbSet<StudyTracker.Models.Course> Courses{ get; set; } = default!;
    public DbSet<StudyTracker.Models.StudySession> StudySessions { get; set; } = default!;
}
