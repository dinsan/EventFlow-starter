namespace EventFlow.Domain.Deliveries;

public enum DeliveryStatus
{
    Pending = 1,
    InProgress = 2,
    Succeeded = 3,
    RetryScheduled = 4,
    Failed = 5,
    DeadLettered = 6
}
