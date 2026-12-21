using EventFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi("v1");

var app = builder.Build();

app.UseExceptionHandler();
app.MapOpenApi("/openapi/{documentName}.json");
app.MapOpenApi("/openapi/{documentName}");
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "EventFlow API v1");
    options.RoutePrefix = "docs";
});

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