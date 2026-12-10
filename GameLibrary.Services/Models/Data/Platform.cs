namespace GameLibrary.Services.Models.Data;

//Database-facing record; clients use their own service models.
public class Platform
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
}
