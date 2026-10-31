
using Book_Tracker.Core.Models;

namespace Book_Tracker.Data.Models;
public class BookAuthor : IdBase
{
    public Book Book { get; set; } = null!;

    public Author Author { get; set; } = null!;
}