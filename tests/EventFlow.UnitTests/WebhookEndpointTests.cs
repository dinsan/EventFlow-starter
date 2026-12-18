using EventFlow.Domain.Endpoints;

namespace EventFlow.UnitTests;

public sealed class WebhookEndpointTests
{
    [Fact]
    public void Create_accepts_https_destination()
    {
        var endpoint = WebhookEndpoint.Create(Guid.NewGuid(), "https://example.com/hooks", "Primary", DateTimeOffset.UtcNow);
        Assert.True(endpoint.IsEnabled);
    }

    [Fact]
    public void Create_accepts_http_localhost_only_for_local_development()
    {
        var endpoint = WebhookEndpoint.Create(
            Guid.NewGuid(),
            "http://localhost:5000/hooks",
            "Local",
            DateTimeOffset.UtcNow,
            allowInsecureHttpForLocalDevelopment: true);

        Assert.Equal("http", endpoint.Destination.Scheme);
    }

    [Theory]
    [InlineData("http://example.com/hooks")]
    [InlineData("ftp://example.com/hooks")]
    [InlineData("https://user:password@example.com/hooks")]
    public void Create_rejects_untrusted_destination(string destination)
    {
        Assert.Throws<ArgumentException>(() =>
            WebhookEndpoint.Create(Guid.NewGuid(), destination, "", DateTimeOffset.UtcNow));
    }
}
