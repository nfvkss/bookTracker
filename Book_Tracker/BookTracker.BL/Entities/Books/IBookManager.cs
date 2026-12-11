using Book_Tracker.BL.Entities.Books.Entities;

namespace Book_Tracker.BL.Entities.Books;

public interface IBookManager
{
    BookModel CreateBook(CreateBookModel model);
    BookModel UpdateBook(Guid id, UpdateBookModel model);
    void DeleteBook(Guid id);
}
