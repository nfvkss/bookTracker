using System.ComponentModel.DataAnnotations;

namespace Book_Tracker.Server.Controllers.Book.Models;

public class UpdateBookRequest
{
    [Required]
    [MinLength(1)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(1, 100000)]
    public int PageCount { get; set; }

    public bool IsApproved { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "At least one author is required")]
    public List<Guid> AuthorIds { get; set; } = [];
}
