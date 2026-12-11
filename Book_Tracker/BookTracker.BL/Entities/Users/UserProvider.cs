using AutoMapper;
using Book_Tracker.BL.Entities.Users.Entities;
using Book_Tracker.Data.Data;

namespace Book_Tracker.BL.Entities.Users;

public class UserProvider : IUserProvider
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public UserProvider(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public IEnumerable<UserModel> GetUsers(UserModelFilter? filter = null)
    {
        var query = _context.Users.AsQueryable();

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
        var user = _context.Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
        {
            throw new ArgumentException("User not found");
        }

        return _mapper.Map<UserModel>(user);
    }
}
