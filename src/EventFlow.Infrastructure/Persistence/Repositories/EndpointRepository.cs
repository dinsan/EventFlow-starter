using EventFlow.Application.Abstractions.Persistence;
using EventFlow.Domain.Endpoints;
using Microsoft.EntityFrameworkCore;

namespace EventFlow.Infrastructure.Persistence.Repositories;

internal sealed class EndpointRepository(EventFlowDbContext dbContext) :
    IEndpointRepository,
    IWebhookEndpointRepository
{
    public Task AddAsync(WebhookEndpoint endpoint, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return dbContext.WebhookEndpoints.AddAsync(endpoint, cancellationToken).AsTask();
    }

    public Task<WebhookEndpoint?> GetByIdAsync(
        Guid tenantId,
        Guid endpointId,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        if (endpointId == Guid.Empty) throw new ArgumentException("Endpoint ID is required.", nameof(endpointId));
        return dbContext.WebhookEndpoints.AsNoTracking()
            .SingleOrDefaultAsync(x => x.TenantId == tenantId && x.Id == endpointId, cancellationToken);
    }

    public async Task<IReadOnlyList<WebhookEndpoint>> GetEnabledAsync(
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        return await dbContext.WebhookEndpoints.AsNoTracking()
            .Where(x => x.TenantId == tenantId && x.IsEnabled)
            .ToListAsync(cancellationToken);
    }
}
