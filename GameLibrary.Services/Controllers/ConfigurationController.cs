using GameLibrary.Services.Business;
using GameLibrary.Services.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Services.Controllers;

[ApiController]
[Route("api/configuration")]
public sealed class ConfigurationController : ControllerBase
{
    private readonly LibraryManager manager;

    public ConfigurationController(LibraryManager manager)
    {
        this.manager = manager;
    }

    //Every required action is placed below. Fill in one body at a time.
    //Call manager only; repositories and SQL do not belong in controllers.

    [HttpGet]
    public async Task<ActionResult<List<ApplicationConfigurationDto>>> GetAll()
    {
        //STUDENT: Await manager.GetConfigurationAsync() and return the list with Ok.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("ConfigurationController.GetAll remains to be written.");
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApplicationConfigurationDto>> GetById(int id)
    {
        //STUDENT: Await manager.GetConfigurationByIdAsync(id).
        //Return NotFound when the result is null; otherwise return the record with Ok.
        //Replace both placeholder statements below with your implementation.
        await Task.CompletedTask;
        throw new NotImplementedException("ConfigurationController.GetById remains to be written.");
    }
}
