using EventFlow.Domain.Deliveries;

namespace EventFlow.Application.Abstractions.Persistence;

public interface IDeliveryRepository
{
    Task AddAsync(Delivery delivery, CancellationToken cancellationToken);

    Task<Delivery?> GetByIdAsync(
        Guid tenantId,
        Guid deliveryId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Delivery>> GetDueAsync(
        Guid tenantId,
        DateTimeOffset now,
        CancellationToken cancellationToken);
}
