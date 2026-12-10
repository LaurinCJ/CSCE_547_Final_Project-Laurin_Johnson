namespace GameLibrary.Services.Models.Data;

//Database-facing record; clients use their own service models.
public class PlayStatus
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
