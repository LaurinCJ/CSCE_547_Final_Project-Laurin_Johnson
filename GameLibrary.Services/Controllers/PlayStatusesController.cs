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

    //Every required action is placed below. Fill in one body at a time.
    //Call manager only; repositories and SQL do not belong in controllers.

    [HttpGet]
    public async Task<ActionResult<List<PlayStatusDto>>> GetAll()
    {
        //STUDENT: Await manager.GetPlayStatusesAsync() and return the list with Ok.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("PlayStatusesController.GetAll remains to be written.");
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlayStatusDto>> GetById(int id)
    {
        //STUDENT: Await manager.GetPlayStatusAsync(id).
        //Return NotFound when the result is null; otherwise return the record with Ok.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("PlayStatusesController.GetById remains to be written.");
    }
}
