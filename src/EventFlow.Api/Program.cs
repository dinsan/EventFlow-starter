using EventFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddInfrastructure();
builder.Services.AddOpenApi("v1");

var app = builder.Build();

app.UseExceptionHandler();
app.MapOpenApi("/openapi/{documentName}.json");
app.MapOpenApi("/openapi/{documentName}");

app.MapGet("/docs", () => Results.Content(
    """
    <!doctype html>
    <html lang="en">
      <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>EventFlow API Documentation</title>
        <style>
          body { margin: 0; padding: 0; }
        </style>
      </head>
      <body>
        <redoc spec-url="/openapi/v1.json"></redoc>
        <script src="https://cdn.redoc.ly/redoc/latest/bundles/redoc.standalone.js"></script>
      </body>
    </html>
    """,
    "text/html"))
    .WithName("GetApiDocumentation")
    .WithSummary("View API documentation with Redoc")
    .WithTags("System");

app.MapGet("/", () => Results.Ok(new
    {
        name = "EventFlow API",
        version = "0.1.0",
        status = "running"
    }))
    .WithName("GetApiStatus")
    .WithSummary("Get API status")
    .WithTags("System")
    .Produces(StatusCodes.Status200OK);

app.MapGet("/health", () => Results.Ok(new
    {
        status = "healthy",
        timestamp = DateTimeOffset.UtcNow
    }))
    .WithName("GetHealth")
    .WithSummary("Check API process health")
    .WithTags("System")
    .Produces(StatusCodes.Status200OK);

app.Run();

// Required by WebApplicationFactory in integration tests later.
public partial class Program;