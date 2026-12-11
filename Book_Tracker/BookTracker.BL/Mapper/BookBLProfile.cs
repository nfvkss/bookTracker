using AutoMapper;
using Book_Tracker.BL.Entities.Books.Entities;
using Book_Tracker.Data.Models;

namespace Book_Tracker.BL.Mapper;

public class BookBLProfile : Profile
{
    public BookBLProfile()
    {
        CreateMap<Book, BookModel>()
            .ForMember(x => x.Authors, 
                y => y
                    .MapFrom(src => src.BookAuthors.Select(ba => ba.Author)));

        CreateMap<CreateBookModel, Book>()
            .ForMember(x => x.Id, 
                y => y.Ignore())
            .ForMember(x => x.IsApproved, 
                y => y.Ignore())
            .ForMember(x => x.BookAuthors, 
                y => y.Ignore());
    }
}
