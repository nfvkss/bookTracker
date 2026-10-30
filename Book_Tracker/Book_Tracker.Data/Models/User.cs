using Book_Tracker.Core.Models;
namespace Book_Tracker.Data.Models;

public class User: IdBase
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public roles role { get; set; } = roles.USER;
}