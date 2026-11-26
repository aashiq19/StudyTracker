using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudyTracker.Models;

public class StudySession
{
    public Guid Id { get; set; }

    [StringLength(50)]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Start Time")]
    public DateTime StartTime { get; set; } = DateTime.Now;

    [Required]
    [Display(Name = "End Time")]
    public DateTime EndTime { get; set; } = DateTime.Now.AddHours(1);

    [NotMapped]
    public double DurationMinutes => (EndTime - StartTime).TotalMinutes;

    // Foreign key to Course
    [Display(Name = "Course")]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    // Add inside your existing StudySession class:
    [NotMapped]
    [Display(Name = "Schedule Spaced Repetition (1, 3, 7, 14, 30 days)")]
    public bool EnableSpacedRepetition { get; set; }

    public List<StudyReview> Reviews { get; set; } = new();
}
