using Book_Tracker.BL.Entities.Authors.Entities;

namespace Book_Tracker.BL.Entities.Books.Entities;

public class BookModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PageCount { get; set; }
    public bool IsApproved { get; set; }
    public List<AuthorModel> Authors { get; set; } = [];
}
