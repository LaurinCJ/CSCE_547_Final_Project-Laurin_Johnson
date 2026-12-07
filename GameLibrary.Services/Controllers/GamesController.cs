using GameLibrary.Services.Business;
using GameLibrary.Services.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Services.Controllers;

[ApiController]
[Route("api/games")]
public sealed class GamesController : ControllerBase
{
    private readonly LibraryManager manager;

    public GamesController(LibraryManager manager)
    {
        this.manager = manager;
    }

    //Every required action is placed below. Fill in one body at a time.
    //Call manager only; repositories and SQL do not belong in controllers.

    [HttpGet]
    public async Task<ActionResult<List<GameDto>>> GetAll([FromQuery] string? search = null)
    {
        //STUDENT: Await manager.GetGamesAsync(search) and store the returned list.
        //Return that list with Ok so the response is HTTP 200 with JSON.
        //Replace both placeholder statements below with your implementation.
        var result = await manager.GetGamesAsync(search);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameDto>> GetById(int id)
    {
        //STUDENT: Await manager.GetGameAsync(id).
        //Return NotFound when the result is null; otherwise return the record with Ok.
        //Replace both placeholder statements below with your implementation.
        var result = await manager.GetGameAsync(id);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] GameDto game)
    {
        //STUDENT: Await manager.AddGameAsync(game) to obtain the new ID.
        //Return CreatedAtAction targeting GetById, using the new ID for its route and its response body.
        //The HTTP 201 body must be the integer ID, matching the client return type.
        //Replace both placeholder statements below with your implementation.
        var result = await manager.AddGameAsync(game);

        return CreatedAtAction(nameof(GetById), new { id = result }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GameDto game)
    {
        //STUDENT: Set game.Id from the route id, then await manager.UpdateGameAsync(game).
        //Return NoContent for true (HTTP 204) or NotFound for false (HTTP 404).
        //Replace both placeholder statements below with your implementation.
        game.Id = id;
        var result = await manager.UpdateGameAsync(game);

        if(!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        //STUDENT: Await manager.DeleteGameAsync(id).
        //Return NoContent for true (HTTP 204) or NotFound for false (HTTP 404).
        //Replace both placeholder statements below with your implementation.
        var result = await manager.DeleteGameAsync(id);

        if(!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("{gameId:int}/platforms")]
    public async Task<ActionResult<List<PlatformDto>>> GetPlatformsForGame(int gameId)
    {
        //STUDENT: Use manager.GetGameAsync(gameId) to check whether the game exists; return NotFound if missing.
        //Await manager.GetPlatformsForGameAsync(gameId), then return the list with Ok.
        //An existing game with no associations returns an empty list.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("GamesController.GetPlatformsForGame remains to be written.");
    }

    [HttpPost("{gameId:int}/platforms/{platformId:int}")]
    public async Task<ActionResult<bool>> AddGamePlatform(int gameId, int platformId)
    {
        //STUDENT: Check that the game and platform exist using manager.GetGameAsync and manager.GetPlatformAsync.
        //Return NotFound if either record is missing. Otherwise await manager.AddGamePlatformAsync(gameId, platformId).
        //Return its Boolean result with Ok: true means added, false means the pair already exists.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("GamesController.AddGamePlatform remains to be written.");
    }

    [HttpDelete("{gameId:int}/platforms/{platformId:int}")]
    public async Task<ActionResult<bool>> RemoveGamePlatform(int gameId, int platformId)
    {
        //STUDENT: Await manager.RemoveGamePlatformAsync(gameId, platformId).
        //Return its Boolean result with Ok: true means removed, false means the pair did not exist.
        //This operation only removes the association.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("GamesController.RemoveGamePlatform remains to be written.");
    }
}
