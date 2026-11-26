using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace StudyTracker.Models;

[Index(nameof(DueDate), nameof(IsReviewed))]
public class StudyReview
{
    public int Id { get; set; }

    public Guid StudySessionId { get; set; }
    public StudySession? StudySession { get; set; }

    public int IntervalDays { get; set; } // 1, 3, 7, 14, or 30

    public DateTime DueDate { get; set; }

    public bool IsReviewed { get; set; }

    public DateTime? ReviewedAt { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

}
