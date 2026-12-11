using Book_Tracker.BL.Entities.Books.Entities;

namespace Book_Tracker.Server.Controllers.Book.Models;

public class BooksListResponse
{
    public List<BookModel> Books { get; set; } = [];
}
