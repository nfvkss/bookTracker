using Book_Tracker.BL.Entities.Authors.Entities;

namespace Book_Tracker.BL.Entities.Authors;

public interface IAuthorManager
{
    AuthorModel CreateAuthor(CreateAuthorModel model);
    AuthorModel UpdateAuthor(Guid id, UpdateAuthorModel model);
    void DeleteAuthor(Guid id);
}
