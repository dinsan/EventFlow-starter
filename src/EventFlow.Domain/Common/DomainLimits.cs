namespace EventFlow.Domain.Common;

public static class DomainLimits
{
    public const int MaxEventPayloadBytes = 1024 * 1024;
    public const int EventRetentionDays = 30;
    public const int DeliveryRetentionDays = 30;
}
