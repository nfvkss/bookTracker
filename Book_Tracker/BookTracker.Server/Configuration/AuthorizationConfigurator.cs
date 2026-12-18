using Book_Tracker.BL.Auth;
using Book_Tracker.Common.Enums;
using Book_Tracker.Data.Data;
using Book_Tracker.Data.Models;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Book_Tracker.Server.Configuration;

public static class AuthorizationConfigurator
{
    public static void ConfigureAuthorizationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection("IdentityServer")
            .Get<IdentityServerSettings>()
            ?? throw new InvalidOperationException("IdentityServer settings not found.");

        services.AddSingleton(settings);

        services.AddIdentity<User, IdentityRole<Guid>>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddIdentityServer()
            .AddAspNetIdentity<User>()
            .AddInMemoryApiScopes(new[] { new ApiScope("api") })
            .AddInMemoryApiResources(new[]
            {
                new ApiResource("api")
                {
                    Scopes = { "api" },
                    UserClaims = { "role", "email", "name" }
                }
            })
            .AddInMemoryClients(new[]
            {
                new Client
                {
                    ClientId = settings.ClientId,
                    ClientSecrets = { new Secret(settings.ClientSecret.Sha256()) },
                    AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                    AllowedScopes = { "api" },
                    AccessTokenLifetime = 3600
                }
            })
            .AddProfileService<RoleProfileService>();

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.Authority = settings.IdentityServerUrl;
                options.Audience = "api";
                options.RequireHttpsMetadata = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidAudience = "api",
                    ValidateIssuer = true,
                    RoleClaimType = "role"
                };
            });

        services.AddAuthorization();
        services.AddHttpClient();

        services.AddScoped<IAuthProvider>(sp => new AuthProvider(
            sp.GetRequiredService<UserManager<User>>(),
            sp.GetRequiredService<SignInManager<User>>(),
            sp.GetRequiredService<IHttpClientFactory>(),
            settings.IdentityServerUrl,
            settings.ClientId,
            settings.ClientSecret));
    }

    public static void ConfigureAuthorizationApplication(this WebApplication app)
    {
        app.UseIdentityServer();
        app.UseAuthentication();
        app.UseAuthorization();
    }
}