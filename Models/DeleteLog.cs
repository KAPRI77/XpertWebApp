using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class DeleteLog
{
    public int Id { get; set; }

    [Display(Name = "ModuleName")]
    public required string ModuleName { get; set; }

    [Display(Name = "ModuleValue")]
    public required string ModuleValue { get; set; }

    [Display(Name = "Reason")]
    public required string Reason { get; set; }

    [Display(Name = "DeletedBy")]
    public int? DeletedBy { get; set; }

    [Display(Name = "DeletedDate")]
    public required DateTime DeletedDate { get; set; }
}

public class DeleteModel
{
    [Required(ErrorMessage = "ReasonForDeletionIsRequired")]
    [StringLength(64, ErrorMessage = "ReasonForDeletionMaxLengthis64")]
    public required string DeletionReason { get; set; }
}
