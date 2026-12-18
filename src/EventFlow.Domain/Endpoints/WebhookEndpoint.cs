using EventFlow.Domain.Common;

namespace EventFlow.Domain.Endpoints;

public sealed class WebhookEndpoint : Entity, ITenantScoped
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

        if (!TryValidateDestination(destination, allowInsecureHttpForLocalDevelopment, out var uri, out var error))
        {
            throw new ArgumentException(error, nameof(destination));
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
        if (!TryValidateDestination(destination, allowInsecureHttpForLocalDevelopment, out var uri, out var error))
        {
            throw new ArgumentException(error, nameof(destination));
        }
        Destination = uri;
    }

    public bool BelongsTo(Guid tenantId) =>
        tenantId != Guid.Empty && TenantId == tenantId;

    private static bool TryValidateDestination(
        string destination,
        bool allowInsecureHttpForLocalDevelopment,
        out Uri uri,
        out string error)
    {
        uri = null!;
        error = string.Empty;

        if (!Uri.TryCreate(destination, UriKind.Absolute, out var parsedUri))
        {
            error = "A valid absolute destination URL is required.";
            return false;
        }

        uri = parsedUri;
        if (string.IsNullOrWhiteSpace(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo))
        {
            error = "Destination URL is not allowed.";
            return false;
        }

        var isHttps = uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        var isLocalHttp = allowInsecureHttpForLocalDevelopment
            && uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
            && (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                || uri.Host.Equals("127.0.0.1", StringComparison.Ordinal)
                || uri.Host.Equals("::1", StringComparison.Ordinal));

        if (!isHttps && !isLocalHttp)
        {
            error = "Destination must use HTTPS.";
            return false;
        }

        return true;
    }
}
