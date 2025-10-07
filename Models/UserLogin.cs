using System.ComponentModel.DataAnnotations;

namespace XPertWebApp.Models;

public class UserLogin
{
    [Display(Name = "Email")]
    [StringLength(256, ErrorMessage = "Email max Length is 256.")]
    [EmailAddress]
    public required string Email { get; set; }

    [Display(Name = "Password")]
    [DataType(DataType.Password)]
    public required string Password { get; set; }

    [Display(Name = "Remember me?")]
    public bool? RememberMe { get; set; }
}

public class Forgot
{
    [Display(Name = "Email")]
    [StringLength(256, ErrorMessage = "Email max Length is 256.")]
    [EmailAddress]
    public required string Email { get; set; }
}
