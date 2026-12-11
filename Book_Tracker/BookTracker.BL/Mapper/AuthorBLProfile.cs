using AutoMapper;
using Book_Tracker.BL.Entities.Authors.Entities;
using Book_Tracker.Data.Models;

namespace Book_Tracker.BL.Mapper;

public class AuthorBLProfile : Profile
{
    public AuthorBLProfile()
    {
        CreateMap<Author, AuthorModel>();

        CreateMap<CreateAuthorModel, Author>()
            .ForMember(x => x.Id, 
                y => y.Ignore())
            .ForMember(x => x.BookAuthors, 
                y => y.Ignore());
    }
}
