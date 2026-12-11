using AutoMapper;
using Book_Tracker.BL.Entities.Books.Entities;
using Book_Tracker.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Book_Tracker.BL.Entities.Books;

public class BookProvider : IBookProvider
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public BookProvider(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public IEnumerable<BookModel> GetBooks(BookModelFilter? filter = null)
    {
        var query = _context.Books
            .AsNoTracking()
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter?.Title))
        {
            var title = filter.Title.ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(title));
        }

        if (!string.IsNullOrWhiteSpace(filter?.Author))
        {
            var author = filter.Author.ToLower();
            query = query.Where(b => b.BookAuthors.Any(ba =>
                (ba.Author.Name + " " + ba.Author.Surname).ToLower().Contains(author)));
        }

        if (filter?.IsApproved is not null)
        {
            var isApproved = filter.IsApproved.Value;
            query = query.Where(b => b.IsApproved == isApproved);
        }

        var books = query.OrderBy(b => b.Title).ToList();

        return _mapper.Map<IEnumerable<BookModel>>(books);
    }

    public BookModel GetBookInfo(Guid id)
    {
        var book = _context.Books
            .AsNoTracking()
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .FirstOrDefault(b => b.Id == id);

        if (book is null)
        {
            throw new ArgumentException("Book not found");
        }

        return _mapper.Map<BookModel>(book);
    }
}
