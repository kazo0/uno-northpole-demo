var builder = DistributedApplication.CreateBuilder(args);

// Port 5080 is also the app's fallback address (App.xaml.cs), which the WebAssembly head runs on.
var api = builder.AddProject<Projects.NorthPole_Api>("api", launchProfileName: null)
    .WithHttpEndpoint(port: 5080);

var app = builder.AddUnoProject("northpole", "../NorthPole/NorthPole.csproj");

// Starts with the AppHost and gets the API address and the dashboard's telemetry endpoint in its environment.
var desktop = app.AddDesktop().WithReference(api).WaitFor(api);

// Started from the dashboard.
app.AddWebAssembly().WithReference(api).WaitFor(api);

// Self-check: passes the tour folder on to the desktop head (see README).
if (Environment.GetEnvironmentVariable("NORTHPOLE_TOUR") is { Length: > 0 } tour)
{
    desktop.WithEnvironment("NORTHPOLE_TOUR", tour);
}

builder.Build().Run();
