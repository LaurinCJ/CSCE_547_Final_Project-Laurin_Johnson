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

    //Every required action is placed below. Fill in one body at a time.
    //Call manager only; repositories and SQL do not belong in controllers.

    [HttpGet]
    public async Task<ActionResult<List<PlatformDto>>> GetAll([FromQuery] string? search = null)
    {
        //STUDENT: Await manager.GetPlatformsAsync(search) and store the returned list.
        //Return that list with Ok so the response is HTTP 200 with JSON.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("PlatformsController.GetAll remains to be written.");
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlatformDto>> GetById(int id)
    {
        //STUDENT: Await manager.GetPlatformAsync(id).
        //Return NotFound when the result is null; otherwise return the record with Ok.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("PlatformsController.GetById remains to be written.");
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] PlatformDto platform)
    {
        //STUDENT: Await manager.AddPlatformAsync(platform) to obtain the new ID.
        //Return CreatedAtAction targeting GetById, using the new ID for its route and its response body.
        //The HTTP 201 body must be the integer ID, matching the client return type.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("PlatformsController.Create remains to be written.");
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PlatformDto platform)
    {
        //STUDENT: Set platform.Id from the route id, then await manager.UpdatePlatformAsync(platform).
        //Return NoContent for true (HTTP 204) or NotFound for false (HTTP 404).
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("PlatformsController.Update remains to be written.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        //STUDENT: Await manager.DeletePlatformAsync(id).
        //Return NoContent for true (HTTP 204) or NotFound for false (HTTP 404).
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("PlatformsController.Delete remains to be written.");
    }

    [HttpGet("{platformId:int}/games")]
    public async Task<ActionResult<List<GameDto>>> GetGamesForPlatform(int platformId)
    {
        //STUDENT: Use manager.GetPlatformAsync(platformId) to check whether the platform exists; return NotFound if missing.
        //Await manager.GetGamesForPlatformAsync(platformId), then return the list with Ok.
        //An existing platform with no associations returns an empty list.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("PlatformsController.GetGamesForPlatform remains to be written.");
    }
}
