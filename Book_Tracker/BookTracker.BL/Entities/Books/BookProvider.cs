using AutoMapper;
using Book_Tracker.BL.Entities.Books.Entities;
using Book_Tracker.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Book_Tracker.BL.Entities.Books;

public class BookProvider : IBookProvider
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public BookProvider(IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<BookModel> GetBooks(BookModelFilter? filter = null)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var query = db.Books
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
        using var db = _dbContextFactory.CreateDbContext();

        var book = db.Books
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
