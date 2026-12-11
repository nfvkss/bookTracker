using Book_Tracker.Common.Enums;

namespace Book_Tracker.BL.Entities.Users.Entities;

public class UserModelFilter
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public Roles? Role { get; set; }
}
