using EventFlow.Domain.Deliveries;

namespace EventFlow.UnitTests;

public sealed class DeliveryLifecycleTests
{
    [Fact]
    public void Lifecycle_tracks_attempts_and_retry()
    {
        var now = DateTimeOffset.UtcNow;
        var delivery = Delivery.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), now);

        delivery.MarkInProgress();
        Assert.Equal(1, delivery.AttemptCount);
        delivery.ScheduleRetry(now.AddMinutes(1));
        Assert.Equal(DeliveryStatus.RetryScheduled, delivery.Status);

        delivery.MarkInProgress();
        Assert.Equal(2, delivery.AttemptCount);
        delivery.MarkSucceeded();
        Assert.Equal(DeliveryStatus.Succeeded, delivery.Status);
    }

    [Fact]
    public void Invalid_transition_is_rejected()
    {
        var delivery = Delivery.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow);
        Assert.Throws<InvalidOperationException>(() => delivery.MarkSucceeded());
    }
}
