using GameLibrary.Services.Business;
using GameLibrary.Services.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Services.Controllers;

[ApiController]
[Route("api/platforms")]
public sealed class PlatformsController : ControllerBase
{
    private readonly LibraryManager manager;
    public PlatformsController(LibraryManager manager) => this.manager = manager;

    //STUDENT: This file has no HTTP actions yet. Implement the following service calls.
    //Call the business layer, returning DTOs and suitable HTTP status codes.
    //GET api/platforms?search=... -> manager.GetPlatformsAsync
    //GET api/platforms/{id} -> manager.GetPlatformAsync
    //POST api/platforms -> manager.AddPlatformAsync
    //PUT api/platforms/{id} -> manager.UpdatePlatformAsync
    //DELETE api/platforms/{id} -> manager.DeletePlatformAsync
    //GET api/platforms/{platformId}/games -> manager.GetGamesForPlatformAsync
}
