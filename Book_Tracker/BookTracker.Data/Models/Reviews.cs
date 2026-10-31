using Book_Tracker.Core.Models;
namespace Book_Tracker.Data.Models;
public class Reviews: IdBase
{
    public int IdBook { get; set; }
    public int IdUser { get; set; }
    public string? Text { get; set; }
    public DateTime Date { get; set; }
    public int Rating { get; set; }
}