using AutoMapper;
using Book_Tracker.BL.Entities.Authors;
using Book_Tracker.BL.Entities.Authors.Entities;
using Book_Tracker.Server.Controllers.Author.Models;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace Book_Tracker.Server.Controllers.Author;

[ApiController]
[Route("[controller]")]
public class AuthorController : ControllerBase
{
    private readonly IAuthorProvider _authorProvider;
    private readonly IAuthorManager _authorManager;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthorController> _logger;

    public AuthorController(
        IAuthorProvider authorProvider,
        IAuthorManager authorManager,
        IMapper mapper,
        ILogger<AuthorController> logger)
    {
        _authorProvider = authorProvider;
        _authorManager = authorManager;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet("GetAllAuthors")]
    public IActionResult GetAllAuthors()
    {
        var authors = _authorProvider.GetAuthors();
        return Ok(new AuthorsListResponse { Authors = authors.ToList() });
    }

    [HttpGet("GetFilteredAuthors")]
    public IActionResult GetFilteredAuthors([FromQuery] AuthorsFilter filter)
    {
        var authors = _authorProvider.GetAuthors(_mapper.Map<AuthorModelFilter>(filter));
        return Ok(new AuthorsListResponse { Authors = authors.ToList() });
    }

    [HttpGet("GetAuthorInfo/{id:guid}")]
    public IActionResult GetAuthorInfo([FromRoute] Guid id)
    {
        try
        {
            return Ok(_authorProvider.GetAuthorInfo(id));
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Author {Id} not found", id);
            return NotFound(ex.Message);
        }
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost("CreateAuthor")]
    public IActionResult CreateAuthor([FromBody] CreateAuthorRequest request)
    {
        try
        {
            var author = _authorManager.CreateAuthor(_mapper.Map<CreateAuthorModel>(request));
            return CreatedAtAction(nameof(GetAuthorInfo), new { id = author.Id }, author);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to create author");
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("UpdateAuthor/{id:guid}")]
    public IActionResult UpdateAuthor([FromRoute] Guid id, [FromBody] UpdateAuthorRequest request)
    {
        try
        {
            var author = _authorManager.UpdateAuthor(id, _mapper.Map<UpdateAuthorModel>(request));
            return Ok(author);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to update author {Id}", id);
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpDelete("DeleteAuthor/{id:guid}")]
    public IActionResult DeleteAuthor([FromRoute] Guid id)
    {
        try
        {
            _authorManager.DeleteAuthor(id);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to delete author {Id}", id);
            return BadRequest(ex.Message);
        }
    }
}
