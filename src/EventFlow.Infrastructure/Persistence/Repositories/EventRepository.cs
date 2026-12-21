using EventFlow.Application.Abstractions.Persistence;
using EventFlow.Domain.Events;
using Microsoft.EntityFrameworkCore;

namespace EventFlow.Infrastructure.Persistence.Repositories;

internal sealed class EventRepository(EventFlowDbContext dbContext) : IEventRepository
{
    public Task AddAsync(Event @event, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(@event);
        return dbContext.Events.AddAsync(@event, cancellationToken).AsTask();
    }

    public Task<Event?> GetByIdAsync(
        Guid tenantId,
        Guid eventId,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        if (eventId == Guid.Empty) throw new ArgumentException("Event ID is required.", nameof(eventId));

        return dbContext.Events
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == eventId, cancellationToken);
    }

    public Task<bool> ExistsByIdempotencyKeyAsync(
        Guid tenantId,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);

        return dbContext.Events
            .AsNoTracking()
            .AnyAsync(
                x => x.TenantId == tenantId && x.IdempotencyKey == idempotencyKey,
                cancellationToken);
    }
}
