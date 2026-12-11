using Book_Tracker.Common.Enums;

namespace Book_Tracker.BL.Entities.Users.Entities;

public class UserModel
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly CreatedAt { get; set; }
    public Roles Role { get; set; }
}
