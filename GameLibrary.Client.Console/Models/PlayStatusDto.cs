namespace GameLibrary.Client.Console.Models;

//Transport shape kept separate from database implementation.
public class PlayStatusDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
