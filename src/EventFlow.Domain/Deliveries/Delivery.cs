using EventFlow.Domain.Common;

namespace EventFlow.Domain.Deliveries;

public sealed class Delivery : Entity, ITenantScoped
{
    private Delivery(
        Guid id,
        Guid tenantId,
        Guid eventId,
        Guid endpointId,
        DateTimeOffset scheduledAt) : base(id)
    {
        TenantId = tenantId;
        EventId = eventId;
        EndpointId = endpointId;
        ScheduledAt = scheduledAt.ToUniversalTime();
        Status = DeliveryStatus.Pending;
        AttemptCount = 0;
    }

    public Guid TenantId { get; }
    public Guid EventId { get; }
    public Guid EndpointId { get; }
    public DeliveryStatus Status { get; private set; }
    public DateTimeOffset ScheduledAt { get; private set; }
    public int AttemptCount { get; private set; }

    public static Delivery Create(
        Guid tenantId,
        Guid eventId,
        Guid endpointId,
        DateTimeOffset scheduledAt)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        if (eventId == Guid.Empty) throw new ArgumentException("Event ID is required.", nameof(eventId));
        if (endpointId == Guid.Empty) throw new ArgumentException("Endpoint ID is required.", nameof(endpointId));

        return new Delivery(Guid.NewGuid(), tenantId, eventId, endpointId, scheduledAt);
    }

    public void MarkInProgress()
    {
        if (Status != DeliveryStatus.Pending && Status != DeliveryStatus.RetryScheduled)
            throw InvalidTransition("start");
        AttemptCount++;
        Status = DeliveryStatus.InProgress;
    }

    public void MarkSucceeded()
    {
        if (Status != DeliveryStatus.InProgress)
            throw InvalidTransition("succeed");
        Status = DeliveryStatus.Succeeded;
    }

    public void ScheduleRetry(DateTimeOffset nextAttemptAt)
    {
        if (Status != DeliveryStatus.InProgress)
            throw InvalidTransition("schedule retry");
        ScheduledAt = nextAttemptAt.ToUniversalTime();
        Status = DeliveryStatus.RetryScheduled;
    }

    public void MarkFailed()
    {
        if (Status != DeliveryStatus.InProgress)
            throw InvalidTransition("fail");
        Status = DeliveryStatus.Failed;
    }

    public void MarkDeadLettered()
    {
        if (Status != DeliveryStatus.RetryScheduled && Status != DeliveryStatus.Failed)
            throw InvalidTransition("dead-letter");
        Status = DeliveryStatus.DeadLettered;
    }

    public bool BelongsTo(Guid tenantId) =>
        tenantId != Guid.Empty && TenantId == tenantId;

    private InvalidOperationException InvalidTransition(string action) =>
        new($"Cannot {action} a delivery in state {Status}.");
}
