var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => $"Hello from C# in Docker! Host: {Environment.MachineName}, time: {DateTime.UtcNow:u}");
app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();