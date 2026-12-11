using Book_Tracker.BL.Entities.Authors;
using Book_Tracker.BL.Entities.Books;
using Book_Tracker.BL.Entities.Users;

namespace Book_Tracker.Server.Configuration;

public static class ServicesConfigurator
{
    public static void ConfigureServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthorProvider, AuthorProvider>();
        services.AddScoped<IAuthorManager, AuthorManager>();

        services.AddScoped<IBookProvider, BookProvider>();
        services.AddScoped<IBookManager, BookManager>();

        services.AddScoped<IUserProvider, UserProvider>();
        services.AddScoped<IUserManager, UserManager>();
    }
}
