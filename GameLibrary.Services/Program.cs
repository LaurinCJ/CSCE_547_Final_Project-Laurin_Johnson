using GameLibrary.Services.Business;
using GameLibrary.Services.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
string connectionString = builder.Configuration.GetConnectionString("GameLibrary")
    ?? throw new InvalidOperationException("The GameLibrary connection string is missing.");
builder.Services.AddSingleton(new DatabaseConnection(connectionString));
builder.Services.AddScoped<GameRepository>();
builder.Services.AddScoped<PlatformRepository>();
builder.Services.AddScoped<PlayStatusRepository>();
builder.Services.AddScoped<ApplicationConfigurationRepository>();
builder.Services.AddScoped<GamePlatformRepository>();
builder.Services.AddScoped<LibraryManager>();
var app = builder.Build();
app.MapControllers();
app.Run();
