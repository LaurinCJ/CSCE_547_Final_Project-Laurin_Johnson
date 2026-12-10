namespace GameLibrary.Services.Models.Service;

//Transport shape kept separate from database implementation.
public class GameDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public int PlayStatusId { get; set; }
    public string? Notes { get; set; }
}
