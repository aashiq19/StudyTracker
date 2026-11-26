using Microsoft.AspNetCore.Mvc.Rendering;

namespace StudyTracker.Models.ViewModels;

public class StudyReportViewModel
{
    // Filter selections
    public int SelectedYear { get; set; }
    public int SelectedMonth { get; set; }
    public int SelectedWeek { get; set; } // 0 = All weeks in month, 1..5 = specific week

    // Dropdown lists
    public List<SelectListItem> MonthOptions { get; set; } = new();
    public List<SelectListItem> WeekOptions { get; set; } = new();

    // Summary totals
    public double TodayMinutes { get; set; }
    public double WeeklyMinutes { get; set; }
    public double MonthlyMinutes { get; set; }

    public List<CourseStudySummary> CourseBreakdown { get; set; } = new();
    public List<StudySession> FilteredSessions { get; set; } = new();

    public List<string> ChartLabels { get; set; } = new();
    public List<double> ChartHours { get; set; } = new();

    public List<StudyReview> DueReviews { get; set; } = new();
}

public class CourseStudySummary
{
    public string CourseName { get; set; } = string.Empty;
    public double WeeklyMinutes { get; set; }
    public double MonthlyMinutes { get; set; }
}