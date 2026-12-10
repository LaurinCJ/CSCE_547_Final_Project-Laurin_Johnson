namespace GameLibrary.Services.Models.Service;

//Transport shape kept separate from database implementation.
public class ApplicationConfigurationDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
