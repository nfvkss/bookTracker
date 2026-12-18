using Book_Tracker.Common.Enums;
using Microsoft.AspNetCore.Identity;

namespace Book_Tracker.Data.Models;

public class User : IdentityUser<Guid>
{
    public DateOnly CreatedAt { get; set; }
        = DateOnly.FromDateTime(DateTime.Now);

    public Roles Role { get; set; } = Roles.User;
}