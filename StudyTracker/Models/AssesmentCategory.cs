using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudyTracker.Models;

public class AssesmentCategory
{
    public int Id { get; set; }

    [DisplayName("Assesment Category")]
    [Required]
    public string Name { get; set; }
}
