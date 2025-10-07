using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XPertWebApp.Models;

public class ExamStatus : BaseModel
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public long SetExamId { get; set; }

    [Display(Name = "AttemptDate")]
    public DateTime AttemptDate { get; set; }

    [Display(Name = "CompletedDate")]
    public DateTime? CompletedDate { get; set; }

    [Display(Name = "YourScore")]
    public int PercentageScore { get; set; }

    [Display(Name = "CorrectAnswers")]
    public int? NoOfCorrectAnswer { get; set; }
    public int? MinutesTaken { get; set; }

    [Display(Name = "Status")]
    public bool PassStatus { get; set; }

    public SetExam? SetExam { get; set; }
}

public class StudentAssignedExam
{
    public long SetExamId { get; set; }
    public string? ExamName { get; set; }
    public string? AccessLevel { get; set; }
    public string? Status { get; set; }
    public DateTime? AttemptDate { get; set; }
    public int? PassPercentage { get; set; }
    public int? QuestionCount { get; set; }
    public int? NoOfCorrectAnswer { get; set; }
    public int? PercentageScore { get; set; }
    public DateTime? CompletedDate { get; set; }
    public bool? PassStatus { get; set; }
}