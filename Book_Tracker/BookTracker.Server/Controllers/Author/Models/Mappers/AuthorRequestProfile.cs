using AutoMapper;
using Book_Tracker.BL.Entities.Authors.Entities;

namespace Book_Tracker.Server.Controllers.Author.Models.Mappers;

public class AuthorRequestProfile : Profile
{
    public AuthorRequestProfile()
    {
        CreateMap<CreateAuthorRequest, CreateAuthorModel>();
        CreateMap<UpdateAuthorRequest, UpdateAuthorModel>();
        CreateMap<AuthorsFilter, AuthorModelFilter>();
    }
}
