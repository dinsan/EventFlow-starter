using EventFlow.Domain.Tenants;

namespace EventFlow.UnitTests;

public sealed class TenantTests
{
    [Fact]
    public void Create_normalizes_name_and_timestamp()
    {
        var tenant = Tenant.Create("  Acme  ", new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.FromHours(2)));

        Assert.Equal("Acme", tenant.Name);
        Assert.Equal(TimeSpan.Zero, tenant.CreatedAt.Offset);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_rejects_blank_name(string name)
    {
        Assert.Throws<ArgumentException>(() => Tenant.Create(name, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Rename_rejects_name_over_120_characters()
    {
        var tenant = Tenant.Create("Acme", DateTimeOffset.UtcNow);
        Assert.Throws<ArgumentException>(() => tenant.Rename(new string('a', 121)));
    }
}
