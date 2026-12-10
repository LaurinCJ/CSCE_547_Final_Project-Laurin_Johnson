using GameLibrary.Client.Razor.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddHttpClient<LibraryApiClient>(http =>
{
    http.BaseAddress = new Uri(builder.Configuration["ServiceBaseUrl"] ?? "http://localhost:5105/");
});
var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();
