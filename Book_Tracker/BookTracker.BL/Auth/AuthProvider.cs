using Book_Tracker.Common.Enums;
using Book_Tracker.Data.Models;
using Duende.IdentityModel.Client;
using Microsoft.AspNetCore.Identity;
using Book_Tracker.BL.Entities.Users.Entities;

namespace Book_Tracker.BL.Auth;

public class AuthProvider : IAuthProvider
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _identityServerUrl;
    private readonly string _clientId;
    private readonly string _clientSecret;

    public AuthProvider(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IHttpClientFactory httpClientFactory,
        string identityServerUrl,
        string clientId,
        string clientSecret)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _httpClientFactory = httpClientFactory;
        _identityServerUrl = identityServerUrl;
        _clientId = clientId;
        _clientSecret = clientSecret;
    }

    public async Task<AuthTokensResponse> RegisterAsync(RegisterUserModel model)
    {
        if (await _userManager.FindByEmailAsync(model.Email) is not null)
            throw new InvalidOperationException("User with this email already exists");
        
        var user = new User
        {
            UserName = model.UserName,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            Role = Roles.User,
            CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
            throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(e => e.Description)));

        return await AuthorizeUserAsync(model.Email, model.Password);
    }

    public async Task<AuthTokensResponse> AuthorizeUserAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new UnauthorizedAccessException("Invalid email or password");

        var check = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
        if (!check.Succeeded)
            throw new UnauthorizedAccessException("Invalid email or password");

        var client = _httpClientFactory.CreateClient();
        var discovery = await client.GetDiscoveryDocumentAsync(_identityServerUrl);
        if (discovery.IsError)
            throw new InvalidOperationException(discovery.Error);

        var tokenResponse = await client.RequestPasswordTokenAsync(new PasswordTokenRequest
        {
            Address = discovery.TokenEndpoint,
            GrantType = "password",
            ClientId = _clientId,
            ClientSecret = _clientSecret,
            UserName = user.UserName!,
            Password = password,
            Scope = "api"
        });

        if (tokenResponse.IsError)
            throw new UnauthorizedAccessException(tokenResponse.Error);

        return new AuthTokensResponse
        {
            AccessToken = tokenResponse.AccessToken!,
            ExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn),
            User = new UserModel
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                CreatedAt = user.CreatedAt,
                Role = user.Role
            }
        };
    }
}