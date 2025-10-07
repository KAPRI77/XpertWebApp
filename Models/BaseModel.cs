using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XPertWebApp.Models;

public class BaseModel
{
    [Display(Name = "Active")]
    public bool Active { get; set; }

    public Guid? RowGuid { get; set; }

    [Display(Name = "CreatedBy")]
    public int? CreatedBy { get; set; }

    [Display(Name = "CreatedDate")]
    public DateTime? CreatedDate { get; set; }

    [Display(Name = "ModifiedBy")]
    public int? ModifiedBy { get; set; }

    [Display(Name = "ModifiedDate")]
    public DateTime? ModifiedDate { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedDate { get; set; }
}
