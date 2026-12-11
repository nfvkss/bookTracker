using System.ComponentModel.DataAnnotations;
using Book_Tracker.Common.Enums;

namespace Book_Tracker.Server.Controllers.User.Models;

public class UpdateUserRequest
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

    [EnumDataType(typeof(Roles))]
    public Roles Role { get; set; }
}
