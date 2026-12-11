using Book_Tracker.BL.Entities.Users.Entities;

namespace Book_Tracker.BL.Entities.Users;

public interface IUserProvider
{
    IEnumerable<UserModel> GetUsers(UserModelFilter? filter = null);
    UserModel GetUserInfo(Guid id);
}
