using AutoMapper;
using Book_Tracker.BL.Entities.Users.Entities;

namespace Book_Tracker.Server.Controllers.User.Models.Mappers;

public class UserRequestProfile : Profile
{
    public UserRequestProfile()
    {
        CreateMap<CreateUserRequest, CreateUserModel>();
        CreateMap<UpdateUserRequest, UpdateUserModel>();
        CreateMap<UsersFilter, UserModelFilter>();
    }
}
