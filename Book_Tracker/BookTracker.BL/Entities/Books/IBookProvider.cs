using Book_Tracker.BL.Entities.Books.Entities;

namespace Book_Tracker.BL.Entities.Books;

public interface IBookProvider
{
    IEnumerable<BookModel> GetBooks(BookModelFilter? filter = null);
    BookModel GetBookInfo(Guid id);
}
