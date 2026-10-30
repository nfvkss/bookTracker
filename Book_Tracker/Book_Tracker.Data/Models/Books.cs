using Book_Tracker.Core.Models;
namespace Book_Tracker.Data.Models;
public class Book : IdBase
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public bool IsApproved { get; set; }

    public List<BookAuthor> BookAuthors { get; set; } = [];
}