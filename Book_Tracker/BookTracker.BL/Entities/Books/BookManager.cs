using AutoMapper;
using Book_Tracker.BL.Entities.Books.Entities;
using Book_Tracker.Data.Data;
using Book_Tracker.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Book_Tracker.BL.Entities.Books;

public class BookManager : IBookManager
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public BookManager(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public BookModel CreateBook(CreateBookModel model)
    {
        var authors = GetAuthorsOrThrow(model.AuthorIds);

        var entity = _mapper.Map<Book>(model);
        entity.IsApproved = false; // новая книга попадает на модерацию
        entity.BookAuthors = authors.Select(a => new BookAuthor { Author = a }).ToList();

        _context.Books.Add(entity);
        _context.SaveChanges();

        return _mapper.Map<BookModel>(entity);
    }

    public BookModel UpdateBook(Guid id, UpdateBookModel model)
    {
        var entity = _context.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .FirstOrDefault(b => b.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("Book not found");
        }

        var authors = GetAuthorsOrThrow(model.AuthorIds);

        entity.Title = model.Title;
        entity.Description = model.Description;
        entity.PageCount = model.PageCount;
        entity.IsApproved = model.IsApproved;

        _context.BookAuthors.RemoveRange(entity.BookAuthors);
        entity.BookAuthors = authors.Select(a => new BookAuthor { Author = a }).ToList();

        _context.SaveChanges();

        return _mapper.Map<BookModel>(entity);
    }

    public void DeleteBook(Guid id)
    {
        var entity = _context.Books.FirstOrDefault(b => b.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("Book not found");
        }

        _context.Books.Remove(entity);
        _context.SaveChanges();
    }

    private List<Author> GetAuthorsOrThrow(IEnumerable<Guid> authorIds)
    {
        var ids = authorIds.Distinct().ToList();

        var authors = _context.Authors.Where(a => ids.Contains(a.Id)).ToList();

        if (authors.Count != ids.Count)
        {
            throw new ArgumentException("One or more authors not found");
        }

        return authors;
    }
}
