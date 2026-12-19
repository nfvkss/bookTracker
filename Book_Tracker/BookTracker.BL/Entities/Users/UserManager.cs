using AutoMapper;
using Book_Tracker.BL.Entities.Users.Entities;
using Book_Tracker.Data.Data;
using Microsoft.EntityFrameworkCore;
using Book_Tracker.Data.Models;

namespace Book_Tracker.BL.Entities.Users;

public class UserManager : IUserManager
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public UserManager(IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public UserModel CreateUser(CreateUserModel model)
    {
        using var db = _dbContextFactory.CreateDbContext();

        EnsureUnique(db, model.Email, model.PhoneNumber, null);
        
        var entity = _mapper.Map<User>(model);

        db.Users.Add(entity);
        db.SaveChanges();

        return _mapper.Map<UserModel>(entity);
    }

    public UserModel UpdateUser(Guid id, UpdateUserModel model)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var entity = db.Users.FirstOrDefault(u => u.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("User not found");
        }

        EnsureUnique(db, model.Email, model.PhoneNumber, id);

        entity.UserName = model.UserName;
        entity.NormalizedUserName = model.UserName.ToUpperInvariant();

        entity.Email = model.Email;
        entity.NormalizedEmail = model.Email.ToUpperInvariant();
        
        entity.PhoneNumber = model.PhoneNumber;
        entity.Role = model.Role;

        db.SaveChanges();

        return _mapper.Map<UserModel>(entity);
    }

    public void DeleteUser(Guid id)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var entity = db.Users.FirstOrDefault(u => u.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("User not found");
        }

        db.Users.Remove(entity);
        db.SaveChanges();
    }

    // Бизнес-правило: email и телефон уникальны (в БД есть уникальные индексы)
    private void EnsureUnique(AppDbContext db, string email, string phoneNumber, Guid? currentUserId)
    {
        if (db.Users.Any(u => u.Email == email && u.Id != currentUserId))
        {
            throw new ArgumentException("User with this email already exists");
        }

        if (db.Users.Any(u => u.PhoneNumber == phoneNumber && u.Id != currentUserId))
        {
            throw new ArgumentException("User with this phone number already exists");
        }
    }
}
