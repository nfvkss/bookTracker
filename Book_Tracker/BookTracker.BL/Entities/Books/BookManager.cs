using AutoMapper;
using Book_Tracker.BL.Entities.Books.Entities;
using Book_Tracker.Data.Data;
using Book_Tracker.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Book_Tracker.BL.Entities.Books;

public class BookManager : IBookManager
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public BookManager(IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public BookModel CreateBook(CreateBookModel model)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var authors = GetAuthorsOrThrow(db, model.AuthorIds);

        var entity = _mapper.Map<Book>(model);
        entity.IsApproved = false; // новая книга попадает на модерацию
        entity.BookAuthors = authors.Select(a => new BookAuthor { Author = a }).ToList();

        db.Books.Add(entity);
        db.SaveChanges();

        return _mapper.Map<BookModel>(entity);
    }

    public BookModel UpdateBook(Guid id, UpdateBookModel model)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var entity = db.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .FirstOrDefault(b => b.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("Book not found");
        }

        var authors = GetAuthorsOrThrow(db, model.AuthorIds);

        entity.Title = model.Title;
        entity.Description = model.Description;
        entity.PageCount = model.PageCount;
        entity.IsApproved = model.IsApproved;

        db.BookAuthors.RemoveRange(entity.BookAuthors);
        entity.BookAuthors = authors.Select(a => new BookAuthor { Author = a }).ToList();

        db.SaveChanges();

        return _mapper.Map<BookModel>(entity);
    }

    public void DeleteBook(Guid id)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var entity = db.Books.FirstOrDefault(b => b.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("Book not found");
        }

        db.Books.Remove(entity);
        db.SaveChanges();
    }

    private List<Author> GetAuthorsOrThrow(AppDbContext db, IEnumerable<Guid> authorIds)
    {
        var ids = authorIds.Distinct().ToList();

        var authors = db.Authors.Where(a => ids.Contains(a.Id)).ToList();

        if (authors.Count != ids.Count)
        {
            throw new ArgumentException("One or more authors not found");
        }

        return authors;
    }
}
