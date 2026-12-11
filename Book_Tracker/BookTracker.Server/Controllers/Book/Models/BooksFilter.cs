namespace Book_Tracker.Server.Controllers.Book.Models;

public class BooksFilter
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public bool? IsApproved { get; set; }
}
