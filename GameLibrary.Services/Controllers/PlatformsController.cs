using GameLibrary.Services.Business;
using GameLibrary.Services.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Services.Controllers;

[ApiController]
[Route("api/platforms")]
public sealed class PlatformsController : ControllerBase
{
    private readonly LibraryManager manager;

    public PlatformsController(LibraryManager manager)
    {
        this.manager = manager;
    }


    [HttpGet]
    public async Task<ActionResult<List<PlatformDto>>> GetAll([FromQuery] string? search = null)
    {
        var platforms = await manager.GetAllPlatformsAsync(search);
        return Ok(platforms);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlatformDto>> GetById(int id)
    {
        var platform = await manager.GetPlatformByIdAsync(id);
        if (platform is null) return NotFound();
        return Ok(platform);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] PlatformDto platform)
    {
        int newId = await manager.AddPlatformAsync(platform);
        return CreatedAtAction(nameof(GetById), new { id = newId }, newId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PlatformDto platform)
    {
        //The route determines which record is updated.
        platform.Id = id;
        bool updated = await manager.UpdatePlatformAsync(platform);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await manager.DeletePlatformAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpGet("{platformId:int}/games")]
    public async Task<ActionResult<List<GameDto>>> GetGamesForPlatform(int platformId)
    {
        var platform = await manager.GetPlatformByIdAsync(platformId);
        if (platform is null) return NotFound();
        var games = await manager.GetGamesForPlatformAsync(platformId);
        return Ok(games);
    }
}
