using EventFlow.Domain.Events;

namespace EventFlow.Application.Abstractions.Persistence;

public interface IEventRepository
{
    Task AddAsync(Event @event, CancellationToken cancellationToken);

    Task<Event?> GetByIdAsync(
        Guid tenantId,
        Guid eventId,
        CancellationToken cancellationToken);

    Task<bool> ExistsByIdempotencyKeyAsync(
        Guid tenantId,
        string idempotencyKey,
        CancellationToken cancellationToken);
}
