using AutoMapper;
using Book_Tracker.BL.Entities.Authors.Entities;
using Book_Tracker.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Book_Tracker.BL.Entities.Authors;

public class AuthorProvider : IAuthorProvider
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public AuthorProvider(IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<AuthorModel> GetAuthors(AuthorModelFilter? filter = null)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var query = db.Authors.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter?.Name))
        {
            var name = filter.Name.ToLower();
            query = query.Where(a => a.Name.ToLower().Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(filter?.Surname))
        {
            var surname = filter.Surname.ToLower();
            query = query.Where(a => a.Surname.ToLower().Contains(surname));
        }

        var authors = query
            .OrderBy(a => a.Surname)
            .ThenBy(a => a.Name)
            .ToList();

        return _mapper.Map<IEnumerable<AuthorModel>>(authors);
    }

    public AuthorModel GetAuthorInfo(Guid id)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var author = db.Authors.FirstOrDefault(a => a.Id == id);

        if (author is null)
        {
            throw new ArgumentException("Author not found");
        }

        return _mapper.Map<AuthorModel>(author);
    }
}