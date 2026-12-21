using EventFlow.Domain.Deliveries;
using EventFlow.Domain.Endpoints;
using EventFlow.Domain.Events;
using EventFlow.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace EventFlow.Infrastructure.Persistence;

public sealed class EventFlowDbContext : DbContext
{
    public EventFlowDbContext(DbContextOptions<EventFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<WebhookEndpoint> WebhookEndpoints => Set<WebhookEndpoint>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EventFlowDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
