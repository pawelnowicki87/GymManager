#:package Google.Apis.Auth@1.79.0
#:property PublishAot=false

using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using System.Diagnostics;
using System.Text.Json;

const string projectPath = "GymManager/GymManager.UI.csproj";
if (args.Length != 1 || !File.Exists(args[0]) || !File.Exists(projectPath))
{
    Console.Error.WriteLine("Uruchom z katalogu GymManager: dotnet run --file tools/AuthorizeGmail.cs -- <plik-klienta-OAuth.json>");
    return 1;
}

using var clientJson = JsonDocument.Parse(await File.ReadAllTextAsync(args[0]));
var clientId = GetDesktopClientSetting(clientJson.RootElement, "client_id");
var clientSecret = GetDesktopClientSetting(clientJson.RootElement, "client_secret");
if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
{
    Console.Error.WriteLine("Wybierz plik JSON klienta OAuth typu Aplikacja komputerowa z Google Cloud.");
    return 1;
}

using var flow = new PkceGoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
{
    ClientSecrets = new ClientSecrets { ClientId = clientId, ClientSecret = clientSecret },
    Scopes = new[] { "https://www.googleapis.com/auth/gmail.send" },
    Prompt = "consent select_account"
});

using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
var authorization = new AuthorizationCodeInstalledApp(flow, new LocalServerCodeReceiver());
var credential = await authorization.AuthorizeAsync("gymmanager-sender", timeout.Token);
var refreshToken = credential.Token.RefreshToken;
if (string.IsNullOrWhiteSpace(refreshToken))
{
    Console.Error.WriteLine("Google nie zwrócił tokena odświeżania. Ponów autoryzację konta nadawcy.");
    return 1;
}

var saveSecrets = new ProcessStartInfo("dotnet")
{
    UseShellExecute = false,
    RedirectStandardInput = true
};
saveSecrets.ArgumentList.Add("user-secrets");
saveSecrets.ArgumentList.Add("set");
saveSecrets.ArgumentList.Add("--project");
saveSecrets.ArgumentList.Add(projectPath);

using var process = Process.Start(saveSecrets) ?? throw new InvalidOperationException("Nie można uruchomić dotnet user-secrets.");
await process.StandardInput.WriteAsync(JsonSerializer.Serialize(new Dictionary<string, string>
{
    ["Gmail:ClientId"] = clientId,
    ["Gmail:ClientSecret"] = clientSecret,
    ["Gmail:RefreshToken"] = refreshToken
}));
process.StandardInput.Close();
await process.WaitForExitAsync();

if (process.ExitCode == 0)
    Console.WriteLine("Zapisano autoryzację Gmaila. Uruchom ponownie GymManager w środowisku Development.");

return process.ExitCode;

static string? GetDesktopClientSetting(JsonElement root, string name)
{
    if (root.ValueKind == JsonValueKind.Object
        && root.TryGetProperty("installed", out var installed)
        && installed.ValueKind == JsonValueKind.Object
        && installed.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String)
    {
        return value.GetString();
    }

    return null;
}
