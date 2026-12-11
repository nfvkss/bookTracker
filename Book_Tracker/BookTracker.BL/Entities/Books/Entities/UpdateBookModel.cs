namespace Book_Tracker.BL.Entities.Books.Entities;

public class UpdateBookModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PageCount { get; set; }
    public bool IsApproved { get; set; }
    public List<Guid> AuthorIds { get; set; } = [];
}
