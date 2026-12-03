using GameLibrary.Services.Business;
using GameLibrary.Services.Models.Service;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Services.Controllers;

[ApiController]
[Route("api/games")]
public sealed class GamesController : ControllerBase
{
    private readonly LibraryManager manager;
    public GamesController(LibraryManager manager) => this.manager = manager;

    //STUDENT: This file has no HTTP actions yet. Implement the following service calls.
    //Call the business layer, returning DTOs and suitable HTTP status codes.
    //GET api/games?search=... -> manager.GetGamesAsync
    //GET api/games/{id} -> manager.GetGameAsync
    //POST api/games -> manager.AddGameAsync
    //PUT api/games/{id} -> manager.UpdateGameAsync
    //DELETE api/games/{id} -> manager.DeleteGameAsync
    //GET api/games/{gameId}/platforms -> manager.GetPlatformsForGameAsync
    //POST api/games/{gameId}/platforms/{platformId} -> manager.AddGamePlatformAsync
    //DELETE api/games/{gameId}/platforms/{platformId} -> manager.RemoveGamePlatformAsync
}
