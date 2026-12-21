using EventFlow.Application.Abstractions.Persistence;
using EventFlow.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace EventFlow.Infrastructure.Persistence.Repositories;

internal sealed class TenantRepository(EventFlowDbContext dbContext) : ITenantRepository
{
    public Task AddAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        return dbContext.Tenants.AddAsync(tenant, cancellationToken).AsTask();
    }

    public Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        return dbContext.Tenants.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == tenantId, cancellationToken);
    }
}
