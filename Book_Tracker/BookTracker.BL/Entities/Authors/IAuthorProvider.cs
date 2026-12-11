using Book_Tracker.BL.Entities.Authors.Entities;

namespace Book_Tracker.BL.Entities.Authors;

public interface IAuthorProvider
{
    IEnumerable<AuthorModel> GetAuthors(AuthorModelFilter? filter = null);
    AuthorModel GetAuthorInfo(Guid id);
}
