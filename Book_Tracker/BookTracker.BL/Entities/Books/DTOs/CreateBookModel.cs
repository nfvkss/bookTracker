namespace Book_Tracker.BL.Entities.Books.Entities;

public class CreateBookModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PageCount { get; set; }
    public List<Guid> AuthorIds { get; set; } = [];
}
