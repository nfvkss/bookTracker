using AutoMapper;
using Book_Tracker.BL.Entities.Books;
using Book_Tracker.BL.Entities.Books.Entities;
using Book_Tracker.Server.Controllers.Book.Models;
using Microsoft.AspNetCore.Mvc;

namespace Book_Tracker.Server.Controllers.Book;

[ApiController]
[Route("[controller]")] 
public class BookController : ControllerBase
{
    private readonly IBookProvider _bookProvider;
    private readonly IBookManager _bookManager;
    private readonly IMapper _mapper;
    private readonly ILogger<BookController> _logger;

    public BookController(
        IBookProvider bookProvider,
        IBookManager bookManager,
        IMapper mapper,
        ILogger<BookController> logger)
    {
        _bookProvider = bookProvider;
        _bookManager = bookManager;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAllBooks()
    {
        var books = _bookProvider.GetBooks();
        return Ok(new BooksListResponse { Books = books.ToList() });
    }

    [HttpGet("filter")] // писать назв метода
    public IActionResult GetFilteredBooks([FromQuery] BooksFilter filter)
    {
        var books = _bookProvider.GetBooks(_mapper.Map<BookModelFilter>(filter));
        return Ok(new BooksListResponse { Books = books.ToList() });
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetBookInfo([FromRoute] Guid id)
    {
        try
        {
            return Ok(_bookProvider.GetBookInfo(id));
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Book {Id} not found", id);
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public IActionResult CreateBook([FromBody] CreateBookRequest request)
    {
        try
        {
            var book = _bookManager.CreateBook(_mapper.Map<CreateBookModel>(request));
            return CreatedAtAction(nameof(GetBookInfo), new { id = book.Id }, book);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to create book");
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public IActionResult UpdateBook([FromRoute] Guid id, [FromBody] UpdateBookRequest request)
    {
        try
        {
            var book = _bookManager.UpdateBook(id, _mapper.Map<UpdateBookModel>(request));
            return Ok(book);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to update book {Id}", id);
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public IActionResult DeleteBook([FromRoute] Guid id)
    {
        try
        {
            _bookManager.DeleteBook(id);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to delete book {Id}", id);
            return BadRequest(ex.Message);
        }
    }
}
