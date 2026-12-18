using EventFlow.Domain.Common;

namespace EventFlow.Domain.Endpoints;

public sealed class WebhookEndpoint : Entity
{
    private WebhookEndpoint(
        Guid id,
        Guid tenantId,
        Uri destination,
        string description,
        DateTimeOffset createdAt) : base(id)
    {
        TenantId = tenantId;
        Destination = destination;
        Description = description;
        CreatedAt = createdAt;
        IsEnabled = true;
    }

    public Guid TenantId { get; }

    public Uri Destination { get; private set; }

    public string Description { get; private set; }

    public bool IsEnabled { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public static WebhookEndpoint Create(
        Guid tenantId,
        string destination,
        string description,
        DateTimeOffset now,
        bool allowInsecureHttpForLocalDevelopment = false)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));
        }

        if (!Uri.TryCreate(destination, UriKind.Absolute, out var uri))
        {
            throw new ArgumentException("A valid absolute destination URL is required.", nameof(destination));
        }

        var isHttps = uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        var isLocalHttp = allowInsecureHttpForLocalDevelopment
            && uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
            && (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                || uri.Host.Equals("127.0.0.1", StringComparison.Ordinal));

        if (!isHttps && !isLocalHttp)
        {
            throw new ArgumentException("Destination must use HTTPS.", nameof(destination));
        }

        if (string.IsNullOrWhiteSpace(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new ArgumentException("Destination URL is not allowed.", nameof(destination));
        }

        var normalizedDescription = description?.Trim() ?? string.Empty;
        if (normalizedDescription.Length > 200)
        {
            throw new ArgumentException("Description cannot exceed 200 characters.", nameof(description));
        }

        return new WebhookEndpoint(
            Guid.NewGuid(),
            tenantId,
            uri,
            normalizedDescription,
            now);
    }

    public void Disable() => IsEnabled = false;

    public void Enable() => IsEnabled = true;

    public void UpdateDestination(
        string destination,
        bool allowInsecureHttpForLocalDevelopment = false)
    {
        if (!Uri.TryCreate(destination, UriKind.Absolute, out var uri))
        {
            throw new ArgumentException("A valid absolute destination URL is required.", nameof(destination));
        }

        var isHttps = uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        var isLocalHttp = allowInsecureHttpForLocalDevelopment
            && uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
            && (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                || uri.Host.Equals("127.0.0.1", StringComparison.Ordinal));

        if ((!isHttps && !isLocalHttp) || !string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new ArgumentException("Destination must use HTTPS and cannot contain URL credentials.", nameof(destination));
        }

        Destination = uri;
    }
}
