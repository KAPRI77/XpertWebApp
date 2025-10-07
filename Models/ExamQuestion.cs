using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class ExamQuestion : BaseModel
{
    public long Id { get; set; }
    public long SetExamId { get; set; }
    public required string QText { get; set; }
    public required string OptionA { get; set; }
    public required string OptionB { get; set; }
    public  required string OptionC { get; set; }
    public required string OptionD { get; set; }
    public string? CorrectOption { get; set; }
}

public class ExamQuiz
{
    public SetExam? SetExam { get; set; }
    public List<ExamQuestion>? examQuestions { get; set; }

    [Display(Name = "StudentName")]
    public string? Studentname { get; set; }

    [Display(Name = "AttemptDate")]
    public DateTime? AttemptDate { get; set; }
}

// Define the model for exam submission
public class ExamSubmissionModel
{
    public long ExamId { get; set; }
    public List<QuestionAnswer> SelectedAnswers { get; set; }
}

// Define the model for each question-answer pair
public class QuestionAnswer
{
    public long QuestionId { get; set; }
    public required string SelectedOption { get; set; }
}

