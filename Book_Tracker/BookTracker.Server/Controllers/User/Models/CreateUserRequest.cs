using System.ComponentModel.DataAnnotations;

namespace Book_Tracker.Server.Controllers.User.Models;

public class CreateUserRequest
{
    [Required]
    [MinLength(1)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;
}
