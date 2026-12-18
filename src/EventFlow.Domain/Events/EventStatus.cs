namespace EventFlow.Domain.Events;

public enum EventStatus
{
    Accepted = 1,
    Processing = 2,
    Completed = 3,
    CompletedWithFailures = 4
}
