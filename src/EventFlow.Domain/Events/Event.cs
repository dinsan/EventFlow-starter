using EventFlow.Domain.Common;

namespace EventFlow.Domain.Events;

public sealed class Event : Entity
{
    private Event(
        Guid id,
        Guid tenantId,
        string eventType,
        string payload,
        string idempotencyKey,
        DateTimeOffset occurredAt,
        DateTimeOffset acceptedAt) : base(id)
    {
        TenantId = tenantId;
        EventType = eventType;
        Payload = payload;
        IdempotencyKey = idempotencyKey;
        OccurredAt = occurredAt;
        AcceptedAt = acceptedAt;
        Status = EventStatus.Accepted;
    }

    public Guid TenantId { get; }

    public string EventType { get; }

    // Stored as raw JSON text initially. Validate JSON at the application/API boundary.
    public string Payload { get; }

    public string IdempotencyKey { get; }

    public DateTimeOffset OccurredAt { get; }

    public DateTimeOffset AcceptedAt { get; }

    public EventStatus Status { get; private set; }

    public static Event Create(
        Guid tenantId,
        string eventType,
        string payload,
        string idempotencyKey,
        DateTimeOffset occurredAt,
        DateTimeOffset acceptedAt)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        }

        var normalizedType = eventType?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedType) || normalizedType.Length > 200)
        {
            throw new ArgumentException("Event type must contain 1 to 200 characters.", nameof(eventType));
        }

        if (string.IsNullOrWhiteSpace(payload))
        {
            throw new ArgumentException("Event payload is required.", nameof(payload));
        }

        if (string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Length > 200)
        {
            throw new ArgumentException("Idempotency key must contain 1 to 200 characters.", nameof(idempotencyKey));
        }

        if (acceptedAt < occurredAt)
        {
            throw new ArgumentException("Accepted time cannot be earlier than occurred time.", nameof(acceptedAt));
        }

        return new Event(
            Guid.NewGuid(),
            tenantId,
            normalizedType,
            payload,
            idempotencyKey,
            occurredAt,
            acceptedAt);
    }

    public void MarkProcessing()
    {
        if (Status != EventStatus.Accepted)
        {
            throw new InvalidOperationException($"Cannot process an event in state {Status}.");
        }

        Status = EventStatus.Processing;
    }

    public void MarkCompleted()
    {
        if (Status != EventStatus.Processing)
        {
            throw new InvalidOperationException($"Cannot complete an event in state {Status}.");
        }

        Status = EventStatus.Completed;
    }

    public void MarkCompletedWithFailures()
    {
        if (Status != EventStatus.Processing)
        {
            throw new InvalidOperationException($"Cannot complete an event in state {Status}.");
        }

        Status = EventStatus.CompletedWithFailures;
    }
}
