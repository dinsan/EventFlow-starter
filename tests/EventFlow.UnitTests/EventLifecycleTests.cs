using EventFlow.Domain.Events;

namespace EventFlow.UnitTests;

public sealed class EventLifecycleTests
{
    [Fact]
    public void Lifecycle_moves_through_valid_states()
    {
        var now = DateTimeOffset.UtcNow;
        var @event = Event.Create(Guid.NewGuid(), "order.created", """{"orderId":42}""", "idem-1", now, now);

        @event.MarkProcessing();
        Assert.Equal(EventStatus.Processing, @event.Status);

        @event.MarkCompleted();
        Assert.Equal(EventStatus.Completed, @event.Status);
    }

    [Fact]
    public void Mark_processing_is_rejected_from_completed()
    {
        var now = DateTimeOffset.UtcNow;
        var @event = Event.Create(Guid.NewGuid(), "order.created", "{}", "idem-1", now, now);
        @event.MarkProcessing();
        @event.MarkCompleted();

        Assert.Throws<InvalidOperationException>(() => @event.MarkProcessing());
    }

    [Fact]
    public void Create_rejects_invalid_json()
    {
        var now = DateTimeOffset.UtcNow;
        Assert.Throws<ArgumentException>(() =>
            Event.Create(Guid.NewGuid(), "order.created", "{invalid", "idem-1", now, now));
    }
}
