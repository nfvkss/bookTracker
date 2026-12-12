using AutoMapper;
using Book_Tracker.BL.Entities.Authors.Entities;
using Book_Tracker.Data.Data;
using Microsoft.EntityFrameworkCore;
using Book_Tracker.Data.Models;

namespace Book_Tracker.BL.Entities.Authors;

public class AuthorManager : IAuthorManager
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public AuthorManager(IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public AuthorModel CreateAuthor(CreateAuthorModel model)
    {
        using var db = _dbContextFactory.CreateDbContext();

        ValidateDates(model.DataOfBirth, model.DataOfDeath);

        var entity = _mapper.Map<Author>(model);

        db.Authors.Add(entity);
        db.SaveChanges();

        return _mapper.Map<AuthorModel>(entity);
    }

    public AuthorModel UpdateAuthor(Guid id, UpdateAuthorModel model)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var entity = db.Authors.FirstOrDefault(a => a.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("Author not found");
        }

        ValidateDates(model.DataOfBirth, model.DataOfDeath);

        entity.Name = model.Name;
        entity.Surname = model.Surname;
        entity.PatronymicName = model.PatronymicName;
        entity.DataOfBirth = model.DataOfBirth;
        entity.DataOfDeath = model.DataOfDeath;
        entity.Bio = model.Bio;

        db.SaveChanges();

        return _mapper.Map<AuthorModel>(entity);
    }

    public void DeleteAuthor(Guid id)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var entity = db.Authors.FirstOrDefault(a => a.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("Author not found");
        }

        db.Authors.Remove(entity);
        db.SaveChanges();
    }

    private static void ValidateDates(DateOnly? birth, DateOnly? death)
    {
        if (birth.HasValue && death.HasValue && death < birth)
        {
            throw new ArgumentException("Date of death cannot be earlier than date of birth");
        }
    }
}
