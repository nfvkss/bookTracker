using AutoMapper;
using Book_Tracker.BL.Entities.Users.Entities;
using Book_Tracker.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Book_Tracker.BL.Entities.Users;

public class UserProvider : IUserProvider
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public UserProvider(IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<UserModel> GetUsers(UserModelFilter? filter = null)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var query = db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter?.UserName))
        {
            var userName = filter.UserName.ToLower();
            query = query.Where(u => u.UserName.ToLower().Contains(userName));
        }

        if (!string.IsNullOrWhiteSpace(filter?.Email))
        {
            var email = filter.Email.ToLower();
            query = query.Where(u => u.Email.ToLower().Contains(email));
        }

        if (filter?.Role is not null)
        {
            var role = filter.Role.Value;
            query = query.Where(u => u.Role == role);
        }

        var users = query.OrderBy(u => u.UserName).ToList();

        return _mapper.Map<IEnumerable<UserModel>>(users);
    }

    public UserModel GetUserInfo(Guid id)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var user = db.Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
        {
            throw new ArgumentException("User not found");
        }

        return _mapper.Map<UserModel>(user);
    }
}