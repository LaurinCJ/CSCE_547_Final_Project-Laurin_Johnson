namespace GameLibrary.Services.Models.Data;

//Database-facing record; clients use their own service models.
public class ApplicationConfiguration
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
