using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XPertWebApp.Models;

public class SetExam : BaseModel
{
    public long Id { get; set; }

    [Display(Name = "ExamName")]
    [StringLength(64, ErrorMessage = "ExamNamemaxLengthis64")]
    [Required(ErrorMessage = "EnterExamName")]
    public required string ExamName { get; set; }

    [Display(Name = "SelectCourse")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectACourse")]
    public long CourseId { get; set;}

    [Display(Name = "NoofQuestion")]
    public int QuestionCount { get; set; }

    [Display(Name = "PassPercentage")]
    [Range(50, 100, ErrorMessage = "TheValueMustbeBetween50and100")]
    [RegularExpression("^[0-9]+$", ErrorMessage = "PleaseEnterValidNumber")]
    [Required(ErrorMessage = "EnterPassPercentage")]
    public int PassPercentage { get; set; }

    [Display(Name = "AccessLevel")]
    [Required(ErrorMessage = "SelectAccessLevel")]
    public required string AccessLevel { get; set; }

    [Display(Name = "Duration(min)")]
    [Range(1, 1000, ErrorMessage = "TheValueMustbeBetween1and1000")]
    [RegularExpression("^[0-9]+$", ErrorMessage = "PleaseEnterValidNumber")]
    [Required(ErrorMessage = "EnterDuration")]
    public int Duration { get; set; }

    [Display(Name = "IsApproved")]
    public bool? IsApproved { get; set; }

    [NotMapped]
    public List<QuestionModel>? Questions { get; set; }

    public Course? Course { get; set; }
    public List<ExamQuestion>? ExamQuestion { get; set; }
}

public class QuestionModel
{
    public string? Question { get; set; }
    public List<string>? Options { get; set; }
    public string? CorrectOption { get; set; }
}
