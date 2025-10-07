using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class Notification : BaseModel
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }

    public string? Link { get; set; }

    [Display(Name = "Notification Date")]
    public DateTime AssignedDate { get; set; }
    public bool IsRead { get; set; }
}
