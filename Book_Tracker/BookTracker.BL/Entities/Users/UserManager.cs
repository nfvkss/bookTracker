using AutoMapper;
using Book_Tracker.BL.Entities.Users.Entities;
using Book_Tracker.Data.Data;
using Book_Tracker.Data.Models;

namespace Book_Tracker.BL.Entities.Users;

public class UserManager : IUserManager
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public UserManager(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public UserModel CreateUser(CreateUserModel model)
    {
        EnsureUnique(model.Email, model.PhoneNumber, null);
        
        var entity = _mapper.Map<User>(model);

        _context.Users.Add(entity);
        _context.SaveChanges();

        return _mapper.Map<UserModel>(entity);
    }

    public UserModel UpdateUser(Guid id, UpdateUserModel model)
    {
        var entity = _context.Users.FirstOrDefault(u => u.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("User not found");
        }

        EnsureUnique(model.Email, model.PhoneNumber, id);

        entity.UserName = model.UserName;
        entity.Email = model.Email;
        entity.PhoneNumber = model.PhoneNumber;
        entity.Role = model.Role;

        _context.SaveChanges();

        return _mapper.Map<UserModel>(entity);
    }

    public void DeleteUser(Guid id)
    {
        var entity = _context.Users.FirstOrDefault(u => u.Id == id);

        if (entity is null)
        {
            throw new ArgumentException("User not found");
        }

        _context.Users.Remove(entity);
        _context.SaveChanges();
    }

    // Бизнес-правило: email и телефон уникальны (в БД есть уникальные индексы)
    private void EnsureUnique(string email, string phoneNumber, Guid? currentUserId)
    {
        if (_context.Users.Any(u => u.Email == email && u.Id != currentUserId))
        {
            throw new ArgumentException("User with this email already exists");
        }

        if (_context.Users.Any(u => u.PhoneNumber == phoneNumber && u.Id != currentUserId))
        {
            throw new ArgumentException("User with this phone number already exists");
        }
    }
}
