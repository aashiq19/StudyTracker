using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudyTracker.Models;

public class Todo
{
    public int Id { get; set; }

    [Display(Name = "Course")]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    // 3. Optional: Computed property to easily access Course.Name
    [NotMapped]
    [DisplayName("Course Name")]
    public string CourseName => Course?.Name ?? "N/A";

    [Display(Name = "Assessment Category")]
    public int AssesmentCategoryId { get; set; }
    public AssesmentCategory? AssesmentCategory { get; set; }

    [DisplayName("Deadline")]
    [DataType(DataType.Date)]
    public DateTime EndingTime { get; set; } = DateTime.Now;


    [DisplayName("Done")]
    public bool IsCompleted { get; set; } = false;

    [DisplayName("Starting Time")]
    [DataType(DataType.Date)]
    public DateTime StartingDate { get; set; } = DateTime.Now;

    [NotMapped]
    [DisplayName("Time Remaing")]
    public int TimeRemaing
    {
        get
        {
            int c = (EndingTime.Date - DateTime.Now.Date).Days;
            return (c >= 0 ? c : 0);
        }
    }
    [NotMapped]
    [DisplayName("Total Given Days")]
    public int TotalTimeGiven
    {
        get { return (EndingTime.Date - StartingDate.Date).Days; }
    }
}
