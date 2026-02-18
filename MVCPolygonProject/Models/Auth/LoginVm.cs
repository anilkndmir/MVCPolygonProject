using System.ComponentModel.DataAnnotations;

namespace MVCPolygonProject.Models.Auth;

public class LoginVm
{
    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required, MinLength(6)]
    public string Password { get; set; } = null!;
}
