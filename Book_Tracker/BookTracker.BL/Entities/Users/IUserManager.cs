using Book_Tracker.BL.Entities.Users.Entities;

namespace Book_Tracker.BL.Entities.Users;

public interface IUserManager
{
    UserModel CreateUser(CreateUserModel model);
    UserModel UpdateUser(Guid id, UpdateUserModel model);
    void DeleteUser(Guid id);
}
