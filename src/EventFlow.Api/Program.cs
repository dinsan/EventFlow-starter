using EventFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseExceptionHandler();
app.MapGet("/", () => Results.Ok(new
{
    name = "EventFlow API",
    version = "0.1.0",
    status = "running"
}));

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    timestamp = DateTimeOffset.UtcNow
}));

app.Run();

// Required by WebApplicationFactory in integration tests later.
public partial class Program;
