using GameLibrary.Services.Business;
using GameLibrary.Services.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Services.Controllers;

[ApiController]
[Route("api/playstatuses")]
public sealed class PlayStatusesController : ControllerBase
{
    private readonly LibraryManager manager;

    public PlayStatusesController(LibraryManager manager)
    {
        this.manager = manager;
    }


    [HttpGet]
    public async Task<ActionResult<List<PlayStatusDto>>> GetAll()
    {
        var records = await manager.GetAllPlayStatusesAsync();
        return Ok(records);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlayStatusDto>> GetById(int id)
    {
        var record = await manager.GetPlayStatusByIdAsync(id);
        if (record is null) return NotFound();
        return Ok(record);
    }
}
