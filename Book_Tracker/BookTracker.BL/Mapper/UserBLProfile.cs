using AutoMapper;
using Book_Tracker.BL.Entities.Users.Entities;
using Book_Tracker.Data.Models;

namespace Book_Tracker.BL.Mapper;

public class UserBLProfile : Profile
{
    public UserBLProfile()
    {
        CreateMap<User, UserModel>();

        CreateMap<CreateUserModel, User>()
            .ForMember(x => x.Id, 
                y => y.Ignore())
            .ForMember(x => x.CreatedAt, 
                y => y.Ignore())
            .ForMember(x => x.Role, 
                y => y.Ignore());
    }
}
