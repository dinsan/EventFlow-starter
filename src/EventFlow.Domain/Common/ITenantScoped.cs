namespace EventFlow.Domain.Common;

public interface ITenantScoped
{
    Guid TenantId { get; }

    bool BelongsTo(Guid tenantId);
}
