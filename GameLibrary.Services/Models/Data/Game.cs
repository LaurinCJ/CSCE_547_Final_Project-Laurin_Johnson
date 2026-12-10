namespace GameLibrary.Services.Models.Data;

//Database-facing record; clients use their own service models.
public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public int PlayStatusId { get; set; }
    public string? Notes { get; set; }
}
