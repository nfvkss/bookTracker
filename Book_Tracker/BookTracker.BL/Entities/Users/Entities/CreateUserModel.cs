namespace Book_Tracker.BL.Entities.Users.Entities;

public class CreateUserModel
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}
