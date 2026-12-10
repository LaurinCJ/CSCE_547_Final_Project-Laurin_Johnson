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


    [HttpGet]
    public async Task<ActionResult<List<GameDto>>> GetAll([FromQuery] string? search = null)
    {
        var result = await manager.GetAllGamesAsync(search);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameDto>> GetById(int id)
    {
        var result = await manager.GetGameByIdAsync(id);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] GameDto game)
    {
        var result = await manager.AddGameAsync(game);

        return CreatedAtAction(nameof(GetById), new { id = result }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GameDto game)
    {
        game.Id = id;
        var result = await manager.UpdateGameAsync(game);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await manager.DeleteGameAsync(id);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("{gameId:int}/platforms")]
    public async Task<ActionResult<List<PlatformDto>>> GetPlatformsForGame(int gameId)
    {
        var result = await manager.GetGameByIdAsync(gameId);

        if (result == null)
        {
            return NotFound();
        }

        var platResult = await manager.GetPlatformsForGameAsync(gameId);

        return Ok(platResult);
    }

    [HttpPost("{gameId:int}/platforms/{platformId:int}")]
    public async Task<ActionResult<bool>> AddGamePlatform(int gameId, int platformId)
    {
        var result = await manager.GetGameByIdAsync(gameId);
        var platResult = await manager.GetPlatformByIdAsync(platformId);

        if (result == null || platResult == null)
        {
            return NotFound();
        }

        bool gamePlatform = await manager.AddGamePlatformAsync(gameId, platformId);

        return Ok(gamePlatform);
    }

    [HttpDelete("{gameId:int}/platforms/{platformId:int}")]
    public async Task<ActionResult<bool>> RemoveGamePlatform(int gameId, int platformId)
    {
        //Removing a pair never deletes either main record.
        var removed = await manager.RemoveGamePlatformAsync(gameId, platformId);
        return Ok(removed);
    }
}
