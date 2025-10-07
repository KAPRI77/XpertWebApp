using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class Course : BaseModel
{
    public long Id { get; set; }

    [Display(Name = "Department")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectDepartment")]

    public required int DepartmentId { get; set; }

    [Display(Name = "Subject")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectSubject")]
    public required int SubjectId { get; set; }

    [Display(Name = "CourseId")]
    [StringLength(32, ErrorMessage = "CourseIdMax")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "CourseIdContains")]
    [Required(ErrorMessage = "CourseIdRequired")]
    public required string CourseId { get; set; }

    [Display(Name = "CourseName")]
    [StringLength(64, ErrorMessage = "CourseNameMax")]
    [Required(ErrorMessage = "CourseNameRequired")]
    public required string CourseName { get; set; }

    [Display(Name = "Description")]
    [StringLength(256, ErrorMessage = "DescriptionMaxLength")]
    [Required(ErrorMessage = "DescriptionRequired")]
    public required string Description { get; set; }

    [Display(Name = "Duration(min)")]
    [Range(1, 1000, ErrorMessage = "ValueBetween")]
    [RegularExpression("^[0-9]+$", ErrorMessage = "ValidNumber")]
    [Required(ErrorMessage = "DurationRequired")]
    public required int Duration { get; set; }

    [Display(Name = "CreditPoints")]
    [Range(1, 100, ErrorMessage = "ValueBetween")]
    [RegularExpression("^[0-9]+$", ErrorMessage = "ValidNumber")]
    [Required(ErrorMessage = "CreditPointsRequired")]
    public required int CreditPoints { get; set; }

    [Display(Name = "CourseType")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectCourseType")]
    public required int CourseTypeId { get; set; }

    [Display(Name = "Text")]
    public string? TextData { get; set; }

    [Display(Name = "BlogUrl1")]
    [StringLength(128, ErrorMessage = "BlogUrlMax")]
    public string? BlogUrl { get; set; }

    [Display(Name = "VideoUrl1")]
    [StringLength(128, ErrorMessage = "VideoUrlMax")]
    public string? VideoUrl { get; set; }

    [Display(Name = "AudioContent")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectAudio")]
    public int? AudioFileId { get; set; }

    public AudioFile? AudioFile { get; set; }

    [Display(Name = "VideoContent")]
    [Range(1, int.MaxValue, ErrorMessage = "SelectVideo")]
    public int? VideoFileId { get; set; }

    [Display(Name = "IsApproved")]
    public bool? IsApproved { get; set; }

    public VideoFile? VideoFile { get; set; }
    public Department? Department { get; set; }
    public Subject? Subject { get; set; }
}



public class RequiredIfAttribute : ValidationAttribute
{
    public string PropertyName { get; set; }
    public object Value { get; set; }
    public RequiredIfAttribute(string propertyName, object value, string errorMessage = "")
    {
        PropertyName = propertyName;
        ErrorMessage = errorMessage;
        Value = value;
    }
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var instance = validationContext.ObjectInstance;
        var type = instance.GetType();
        var proprtyvalue = type.GetProperty(PropertyName).GetValue(instance, null);
        if (proprtyvalue.ToString() == Value.ToString() && value == null)
        {
            return new ValidationResult(ErrorMessage);
        }
        return ValidationResult.Success;
    }
}


public class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly long _maxFileSize;

    public MaxFileSizeAttribute(long maxFileSize)
    {
        _maxFileSize = maxFileSize;
    }

    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IFormFile file)
        {
            if (file.Length > _maxFileSize)
            {
                return new ValidationResult($"The {validationContext.DisplayName} exceeds the maximum allowed size of {_maxFileSize} bytes.");
            }
        }

        return ValidationResult.Success!;
    }
}