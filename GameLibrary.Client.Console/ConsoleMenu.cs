using GameLibrary.Client.Console.Models;
using GameLibrary.Client.Console.Services;
using System.Text.Json;
using Console = System.Console;

namespace GameLibrary.Client.Console;

//Menus use only the client's service boundary. Database types never enter this project.
internal sealed class ConsoleMenu
{
    private readonly LibraryApiClient api;
    private string applicationTitle = "Video Game Library";
    public ConsoleMenu(LibraryApiClient api) => this.api = api;

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine($"\n{applicationTitle}");
            Console.WriteLine("1. Games   2. Platforms   3. Game/platform associations");
            Console.WriteLine("4. Play statuses   5. Application configuration   0. Exit");
            string? choice = Console.ReadLine();
            if (choice is null or "0") return;
            try
            {
                switch (choice)
                {
                    case "1": await ManageGamesAsync(); break;
                    case "2": await ManagePlatformsAsync(); break;
                    case "3": await ManageAssociationsAsync(); break;
                    case "4": await ShowStatusesAsync(); break;
                    case "5": await ShowConfigurationAsync(); break;
                    default: Console.WriteLine("Choose a listed number."); break;
                }
            }
            catch (EndOfStreamException) { return; }
            catch (Exception ex) when (ex is NotImplementedException or HttpRequestException
                or TaskCanceledException or JsonException or InvalidOperationException)
            {
                Console.WriteLine($"Could not complete the operation: {ex.Message}");
            }
        }
    }

    private async Task ManageGamesAsync()
    {
        Console.WriteLine("1. List/search   2. Get by ID   3. Add   4. Update   5. Delete   0. Back");
        switch (ReadText("Choice: "))
        {
            case "1": ShowGames(await api.GetGamesAsync(ReadText("Search (blank for all): "))); break;
            case "2": ShowGame(await api.GetGameAsync(ReadId())); break;
            case "3":
                Console.WriteLine($"Created game ID: {await api.AddGameAsync(await ReadGameAsync())}");
                break;
            case "4":
                var game = await api.GetGameAsync(ReadId());
                if (game is null) { Console.WriteLine("Game not found."); break; }
                ShowGame(game);
                var updated = await ReadGameAsync();
                updated.Id = game.Id;
                Console.WriteLine(await api.UpdateGameAsync(updated) ? "Game updated." : "Game not found.");
                break;
            case "5":
                int id = ReadId();
                if (ReadText("Delete this game and its associations? Type y: ").Equals("y", StringComparison.OrdinalIgnoreCase))
                    Console.WriteLine(await api.DeleteGameAsync(id) ? "Game deleted." : "Game not found.");
                break;
        }
    }

    private async Task<GameDto> ReadGameAsync()
    {
        string title = ReadText("Title: ");
        int year = ReadNumber("Release year: ");
        foreach (var status in await api.GetPlayStatusesAsync()) Console.WriteLine($"{status.Id}: {status.Name}");
        int statusId = ReadNumber("Play status ID: ");
        string notes = ReadText("Notes (optional): ");
        return new GameDto { Title = title, ReleaseYear = year, PlayStatusId = statusId, Notes = notes };
    }

    private async Task ManagePlatformsAsync()
    {
        Console.WriteLine("1. List/search   2. Get by ID   3. Add   4. Update   5. Delete   0. Back");
        switch (ReadText("Choice: "))
        {
            case "1":
                var platforms = await api.GetPlatformsAsync(ReadText("Search (blank for all): "));
                foreach (var platform in platforms) ShowPlatform(platform);
                if (platforms.Count == 0) Console.WriteLine("No platforms found.");
                break;
            case "2": ShowPlatform(await api.GetPlatformAsync(ReadId())); break;
            case "3": Console.WriteLine($"Created platform ID: {await api.AddPlatformAsync(ReadPlatform())}"); break;
            case "4":
                var platform = await api.GetPlatformAsync(ReadId());
                if (platform is null) { Console.WriteLine("Platform not found."); break; }
                ShowPlatform(platform);
                var updated = ReadPlatform();
                updated.Id = platform.Id;
                Console.WriteLine(await api.UpdatePlatformAsync(updated) ? "Platform updated." : "Platform not found.");
                break;
            case "5":
                int id = ReadId();
                if (ReadText("Delete this platform and its associations? Type y: ").Equals("y", StringComparison.OrdinalIgnoreCase))
                    Console.WriteLine(await api.DeletePlatformAsync(id) ? "Platform deleted." : "Platform not found.");
                break;
        }
    }

    private static PlatformDto ReadPlatform() => new()
    {
        Name = ReadText("Platform name: "),
        Manufacturer = ReadText("Manufacturer: ")
    };

    private Task ManageAssociationsAsync()
    {
        //STUDENT: This whole method needs the association menu and service calls.
        //Support listing platforms for a game, listing games for a platform, adding a pair, and removing a pair.
        //Use existing IDs and the four association methods on LibraryApiClient.
        throw new NotImplementedException("Console association menu remains to be written.");
    }

    private async Task ShowStatusesAsync()
    {
        string input = ReadText("Status ID (blank for all): ");
        if (string.IsNullOrWhiteSpace(input))
        {
            foreach (var status in await api.GetPlayStatusesAsync()) Console.WriteLine($"{status.Id}: {status.Name}");
        }
        else if (int.TryParse(input, out int id))
        {
            var status = await api.GetPlayStatusAsync(id);
            Console.WriteLine(status is null ? "Status not found." : $"{status.Id}: {status.Name}");
        }
        else Console.WriteLine("Enter a whole-number ID.");
    }

    private async Task ShowConfigurationAsync()
    {
        string input = ReadText("Configuration ID (blank for all): ");
        if (string.IsNullOrWhiteSpace(input))
        {
            foreach (var item in await api.GetConfigurationAsync()) ShowConfiguration(item);
        }
        else if (int.TryParse(input, out int id))
        {
            var item = await api.GetConfigurationByIdAsync(id);
            if (item is null) Console.WriteLine("Configuration record not found.");
            else ShowConfiguration(item);
        }
        else Console.WriteLine("Enter a whole-number ID.");
    }

    private void ShowConfiguration(ApplicationConfigurationDto item)
    {
        Console.WriteLine($"{item.Id}: {item.Key} = {item.Value}");
        //The database setting controls the console heading when it is retrieved.
        if (item.Key == "ApplicationTitle") applicationTitle = item.Value;
    }

    private static void ShowGames(List<GameDto> games)
    {
        foreach (var game in games) ShowGame(game);
        if (games.Count == 0) Console.WriteLine("No games found.");
    }

    private static void ShowGame(GameDto? game)
    {
        if (game is null) { Console.WriteLine("Game not found."); return; }
        Console.WriteLine($"[{game.Id}] {game.Title} ({game.ReleaseYear}) | Status ID: {game.PlayStatusId}");
        Console.WriteLine($"    Notes: {game.Notes}");
    }

    private static void ShowPlatform(PlatformDto? platform)
    {
        Console.WriteLine(platform is null ? "Platform not found." : $"[{platform.Id}] {platform.Name} | {platform.Manufacturer}");
    }

    private static int ReadId() => ReadNumber("Record ID: ");

    private static int ReadNumber(string prompt)
    {
        while (true)
        {
            if (int.TryParse(ReadText(prompt), out int value)) return value;
            Console.WriteLine("Enter a whole number.");
        }
    }

    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }
}
