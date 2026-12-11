using Book_Tracker.BL.Entities.Authors.Entities;

namespace Book_Tracker.Server.Controllers.Author.Models;

public class AuthorsListResponse
{
    public List<AuthorModel> Authors { get; set; } = [];
}
