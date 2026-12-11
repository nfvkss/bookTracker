using AutoMapper;
using Book_Tracker.BL.Entities.Books.Entities;

namespace Book_Tracker.Server.Controllers.Book.Models.Mappers;

public class BookRequestProfile : Profile
{
    public BookRequestProfile()
    {
        CreateMap<CreateBookRequest, CreateBookModel>();
        CreateMap<UpdateBookRequest, UpdateBookModel>();
        CreateMap<BooksFilter, BookModelFilter>();
    }
}
