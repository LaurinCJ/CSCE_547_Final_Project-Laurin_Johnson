using GameLibrary.Client.Console.Services;
using GameLibrary.Client.Console;

//An optional first argument overrides the local service address.
string baseUrl = args.Length > 0 ? args[0] : "http://localhost:5105/";
using var http = new HttpClient { BaseAddress = new Uri(baseUrl) };
var api = new LibraryApiClient(http);
await new ConsoleMenu(api).RunAsync();
