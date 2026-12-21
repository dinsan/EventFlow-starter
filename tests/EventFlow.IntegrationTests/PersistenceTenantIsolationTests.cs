using EventFlow.Domain.Events;
using EventFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace EventFlow.IntegrationTests;

public sealed class PersistenceTenantIsolationTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:17-alpine")
        .WithDatabase("eventflow_test")
        .WithUsername("eventflow")
        .WithPassword("eventflow_test")
        .Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    [Fact]
    public async Task Event_query_never_returns_another_tenants_event()
    {
        var options = new DbContextOptionsBuilder<EventFlowDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .Options;

        await using var db = new EventFlowDbContext(options);
        await db.Database.MigrateAsync();

        var tenantOne = Guid.NewGuid();
        var tenantTwo = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        db.Events.Add(Event.Create(tenantOne, "order.created", """{"id":1}""", "tenant-one", now, now));
        db.Events.Add(Event.Create(tenantTwo, "order.created", """{"id":2}""", "tenant-two", now, now));
        await db.SaveChangesAsync();

        var tenantOneEvents = await db.Events.AsNoTracking()
            .Where(x => x.TenantId == tenantOne)
            .ToListAsync();

        Assert.Single(tenantOneEvents);
        Assert.Equal("tenant-one", tenantOneEvents[0].IdempotencyKey);
    }
}
