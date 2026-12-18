using System.Text.Json.Serialization;
using Book_Tracker.Data.Data;
using Book_Tracker.Server.Configuration;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddDbContextFactory<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

services.ConfigureSwaggerServices();
services.ConfigureMapperServices();
services.ConfigureServices();
services.ConfigureAuthorizationServices(builder.Configuration);

services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.ConfigureSwaggerApplication();
app.UseHttpsRedirection();
app.ConfigureAuthorizationApplication();

app.MapControllers();

app.Run();