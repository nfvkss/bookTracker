using Book_Tracker.BL.Entities.Users.Entities;

namespace Book_Tracker.BL.Auth;

public interface IAuthProvider
{
    Task<AuthTokensResponse> RegisterAsync(RegisterUserModel model);
    Task<AuthTokensResponse> AuthorizeUserAsync(string email, string password);
}

public class AuthTokensResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserModel User { get; set; } = null!;
}

public class RegisterUserModel
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
