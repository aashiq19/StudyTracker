using System.ComponentModel;

namespace StudyTracker.Models;

public class Course
{
    public int Id { get; set; }
    [DisplayName("Course Name")]
    public string Name { get; set; }
}
