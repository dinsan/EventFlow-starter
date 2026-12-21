using EventFlow.Application.Abstractions.Persistence;
using EventFlow.Domain.Deliveries;
using Microsoft.EntityFrameworkCore;

namespace EventFlow.Infrastructure.Persistence.Repositories;

internal sealed class DeliveryRepository(EventFlowDbContext dbContext) : IDeliveryRepository
{
    public Task AddAsync(Delivery delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return dbContext.Deliveries.AddAsync(delivery, cancellationToken).AsTask();
    }

    public Task<Delivery?> GetByIdAsync(
        Guid tenantId,
        Guid deliveryId,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        if (deliveryId == Guid.Empty) throw new ArgumentException("Delivery ID is required.", nameof(deliveryId));
        return dbContext.Deliveries.AsNoTracking()
            .SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == deliveryId, cancellationToken);
    }

    public async Task<IReadOnlyList<Delivery>> GetDueAsync(
        Guid tenantId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        var utcNow = now.ToUniversalTime();
        return await dbContext.Deliveries.AsNoTracking()
            .Where(x => x.TenantId == tenantId
                && (x.Status == DeliveryStatus.Pending || x.Status == DeliveryStatus.RetryScheduled)
                && x.ScheduledAt <= utcNow)
            .ToListAsync(cancellationToken);
    }
}
