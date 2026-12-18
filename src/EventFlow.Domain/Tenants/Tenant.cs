using EventFlow.Domain.Common;

namespace EventFlow.Domain.Tenants;

public sealed class Tenant : Entity
{
    private Tenant(Guid id, string name, DateTimeOffset createdAt) : base(id)
    {
        Name = name;
        CreatedAt = createdAt;
    }

    public string Name { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public static Tenant Create(string name, DateTimeOffset now)
    {
        var normalizedName = name?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            throw new ArgumentException("Tenant name is required.", nameof(name));
        }

        if (normalizedName.Length > 120)
        {
            throw new ArgumentException("Tenant name cannot exceed 120 characters.", nameof(name));
        }

        return new Tenant(Guid.NewGuid(), normalizedName, now.ToUniversalTime());
    }

    public void Rename(string name)
    {
        var normalizedName = name?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName) || normalizedName.Length > 120)
        {
            throw new ArgumentException("Tenant name must contain 1 to 120 characters.", nameof(name));
        }

        Name = normalizedName;
    }
}
