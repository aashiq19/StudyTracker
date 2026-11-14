using System.ComponentModel.DataAnnotations;

namespace StudyTracker.Enum;

public enum TaskType
{
    Assignment,
    Quiz,
    Mid,
    Final,
    [Display(Name = "Lab Assignment")]
    LabAssignment,
    [Display(Name = "Lab Quiz")]
    LabQuiz,
    [Display(Name = "Lab Mid")]
    LabMid,
    [Display(Name = "Lab Final")]
    LabFinal
}
