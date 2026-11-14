using StudyTracker.Enum;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudyTracker.Models;

public class Todo
{
    public int Id { get; set; }

    //public Course Course { get; set; }
    // 1. Add the explicit Foreign Key
    public int CourseId { get; set; }

    // 2. Make the navigation property nullable so Create/Edit forms don't fail validation
    public Course? Course { get; set; }

    // 3. Optional: Computed property to easily access Course.Name
    [NotMapped]
    [DisplayName("Course Name")]
    public string CourseName => Course?.Name ?? "N/A";

    [DisplayName("Assesment Type")]
    public TaskType TaskType { get; set; }

    [DataType(DataType.Date)]
    public DateTime EndingTime { get; set; } = DateTime.Now;


    [DisplayName("Done")]
    public bool IsCompleted { get; set; } = false;

    [DataType(DataType.Date)]
    public DateTime StartingDate { get; set; } = DateTime.Now;

    [NotMapped]
    [DisplayName("Time Remaing")]
    public int TimeRemaing
    {
        get { return EndingTime.Day - DateTime.Now.Day >= 0 ? EndingTime.Day - DateTime.Now.Day : 0; }
    }
    [NotMapped]
    [DisplayName("Total Given Days")]
    public int TotalTimeGiven
    {
        get { return EndingTime.Day - StartingDate.Day; }
    }
}
