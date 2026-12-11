using Book_Tracker.BL.Entities.Users.Entities;

namespace Book_Tracker.Server.Controllers.User.Models;

public class UsersListResponse
{
    public List<UserModel> Users { get; set; } = [];
}
