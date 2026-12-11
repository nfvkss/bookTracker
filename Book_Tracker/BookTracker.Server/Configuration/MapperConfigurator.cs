using Book_Tracker.BL.Mapper;
using Book_Tracker.Server.Controllers.Author.Models.Mappers;
using Book_Tracker.Server.Controllers.Book.Models.Mappers;
using Book_Tracker.Server.Controllers.User.Models.Mappers;

namespace Book_Tracker.Server.Configuration;

public static class MapperConfigurator
{
    public static void ConfigureMapperServices(this IServiceCollection services)
    {
        services.AddAutoMapper(config =>
        {
            // BL: Entity <-> BL models
            config.AddProfile<AuthorBLProfile>();
            config.AddProfile<BookBLProfile>();
            config.AddProfile<UserBLProfile>();

            // API: Request/Filter -> BL models
            config.AddProfile<AuthorRequestProfile>();
            config.AddProfile<BookRequestProfile>();
            config.AddProfile<UserRequestProfile>();
        });
    }
}
