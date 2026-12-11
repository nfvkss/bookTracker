using Book_Tracker.Common.Enums;

namespace Book_Tracker.Server.Controllers.User.Models;

public class UsersFilter
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public Roles? Role { get; set; }
}
