using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XPertWebApp.Models;

public class Subject : BaseModel
{
    public int Id { get; set; }

    [Display(Name = "SubjectName")]
    [StringLength(32, ErrorMessage = "SubjectNameMaxLength")]
    [Required(ErrorMessage = "SubjectNameRequired")]
    public required string Name { get; set; }

    [Display(Name = "Description")]
    [StringLength(1024, ErrorMessage = "DescriptionMaxLength")]
    [Required(ErrorMessage = "DescriptionRequired")]
    public required string Description { get; set; }


    [NotMapped]
    public string? DeletionReason { get; set; }

    public bool IsSpanish { get; set; } = false;
    public string Culture { get; set; } = "en";
}
