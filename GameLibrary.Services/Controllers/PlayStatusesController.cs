using GameLibrary.Services.Business;
using GameLibrary.Services.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Services.Controllers;

[ApiController]
[Route("api/playstatuses")]
public sealed class PlayStatusesController : ControllerBase
{
    private readonly LibraryManager manager;
    public PlayStatusesController(LibraryManager manager) => this.manager = manager;

    //STUDENT: This file has no HTTP actions yet. Implement the following service calls.
    //Call the business layer, returning DTOs and suitable HTTP status codes.
    //GET api/playstatuses -> manager.GetPlayStatusesAsync
    //GET api/playstatuses/{id} -> manager.GetPlayStatusAsync
}
