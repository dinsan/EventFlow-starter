using EventFlow.Domain.Tenants;

namespace EventFlow.Application.Abstractions.Persistence;

public interface ITenantRepository
{
    Task AddAsync(Tenant tenant, CancellationToken cancellationToken);
    Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken);
}
