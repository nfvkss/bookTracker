
namespace Book_Tracker.Data.Models;
public class BookAuthor
{
    public Guid IdBook { get; set; }
    public Book Book { get; set; } = null!;

    public Guid IdAuthor { get; set; }
    public Author Author { get; set; } = null!;
}