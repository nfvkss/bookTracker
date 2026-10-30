using Book_Tracker.Core.Models;
namespace Book_Tracker.Data.Models;
public class Author : IdBase
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? PatronymicName { get; set; }
    public DateOnly? DataOfBirth { get; set; }
    public DateOnly? DataOfDeath { get; set; }
    public string? Bio { get; set; }

    public List<BookAuthor> BookAuthors { get; set; } = [];
}