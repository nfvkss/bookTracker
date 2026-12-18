using System.Security.Claims;
using Book_Tracker.Data.Models;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Identity;

namespace Book_Tracker.BL.Auth;

public class RoleProfileService : IProfileService
{
    private readonly UserManager<User> _userManager;

    public RoleProfileService(UserManager<User> userManager) => _userManager = userManager;

    public async Task GetProfileDataAsync(ProfileDataRequestContext context, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(context.Subject);
        if (user is null) return;

        var claims = new List<Claim>
        {
            new("role", user.Role.ToString()),
            new(ClaimTypes.Role, user.Role.ToString()),
            new("email", user.Email ?? string.Empty)
        };

        context.IssuedClaims.AddRange(claims);
    }

    public async Task IsActiveAsync(IsActiveContext context, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(context.Subject);
        context.IsActive = user is not null;
    }
}