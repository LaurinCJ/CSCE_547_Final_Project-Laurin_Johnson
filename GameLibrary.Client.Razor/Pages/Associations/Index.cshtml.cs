using GameLibrary.Client.Razor.Services;

namespace GameLibrary.Client.Razor.Pages.Associations;

//STUDENT: This entire page model needs handlers for the association interface.
public class IndexModel : ServicePageModel
{
    private readonly LibraryApiClient api;
    public IndexModel(LibraryApiClient api) => this.api = api;
    //Add GET handlers for both association lists and POST handlers to add/remove a pair.
    //Use LibraryApiClient exclusively; no database access belongs in this project.
}
