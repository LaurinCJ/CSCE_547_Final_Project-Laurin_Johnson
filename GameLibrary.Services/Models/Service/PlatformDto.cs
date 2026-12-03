namespace GameLibrary.Services.Models.Service;

//Transport shape kept separate from database implementation.
public class PlatformDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
}
