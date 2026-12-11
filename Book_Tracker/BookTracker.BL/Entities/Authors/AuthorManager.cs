using AutoMapper;
using Book_Tracker.BL.Entities.Authors.Entities;
using Book_Tracker.Data.Data;
using Book_Tracker.Data.Models;

namespace Book_Tracker.BL.Entities.Authors;

public class AuthorManager : IAuthorManager
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public AuthorManager(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public AuthorModel CreateAuthor(CreateAuthorModel model)
    {
        ValidateDates(model.DataOfBirth, model.DataOfDeath);

        var entity = _mapper.Map<Author>(model);

        _context.Authors.Add(entity);
        _context.SaveChanges();

        return _mapper.Map<AuthorModel>(entity);
    }

    public AuthorModel UpdateAuthor(Guid id, UpdateAuthorModel model)
    {
        var entity = _context.Authors.FirstOrDefault(a => a.Id == id);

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

        _context.SaveChanges();

        return _mapper.Map<AuthorModel>(entity);
    }

    public void DeleteAuthor(Guid id)
    {
        var entity = _context.Authors.FirstOrDefault(a => a.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("Author not found");
        }

        _context.Authors.Remove(entity);
        _context.SaveChanges();
    }

    private static void ValidateDates(DateOnly? birth, DateOnly? death)
    {
        if (birth.HasValue && death.HasValue && death < birth)
        {
            throw new ArgumentException("Date of death cannot be earlier than date of birth");
        }
    }
}
