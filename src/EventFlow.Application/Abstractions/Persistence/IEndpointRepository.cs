using EventFlow.Domain.Endpoints;

namespace EventFlow.Application.Abstractions.Persistence;

public interface IEndpointRepository
{
    Task AddAsync(WebhookEndpoint endpoint, CancellationToken cancellationToken);

    Task<WebhookEndpoint?> GetByIdAsync(
        Guid tenantId,
        Guid endpointId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<WebhookEndpoint>> GetEnabledAsync(
        Guid tenantId,
        CancellationToken cancellationToken);
}

public interface IWebhookEndpointRepository : IEndpointRepository;
