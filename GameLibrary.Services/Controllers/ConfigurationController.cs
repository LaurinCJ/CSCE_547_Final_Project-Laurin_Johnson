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


    [HttpGet]
    public async Task<ActionResult<List<ApplicationConfigurationDto>>> GetAll()
    {
        var records = await manager.GetAllConfigurationAsync();
        return Ok(records);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApplicationConfigurationDto>> GetById(int id)
    {
        var record = await manager.GetConfigurationByIdAsync(id);
        if (record is null) return NotFound();
        return Ok(record);
    }
}
