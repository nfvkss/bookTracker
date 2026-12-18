using Book_Tracker.Common.Enums;
namespace Book_Tracker.Data.Models;
using Microsoft.AspNetCore.Identity;

public class User: IdentityUser<Guid>
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public Roles Role { get; set; } = Roles.User;
}