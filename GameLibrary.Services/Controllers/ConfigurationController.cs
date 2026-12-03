using GameLibrary.Services.Business;
using GameLibrary.Services.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Services.Controllers;

[ApiController]
[Route("api/configuration")]
public sealed class ConfigurationController : ControllerBase
{
    private readonly LibraryManager manager;
    public ConfigurationController(LibraryManager manager) => this.manager = manager;

    //STUDENT: This file has no HTTP actions yet. Implement the following service calls.
    //Call the business layer, returning DTOs and suitable HTTP status codes.
    //GET api/configuration -> manager.GetConfigurationAsync
    //GET api/configuration/{id} -> manager.GetConfigurationByIdAsync
}
