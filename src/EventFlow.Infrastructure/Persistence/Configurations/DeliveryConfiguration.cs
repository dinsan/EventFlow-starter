using EventFlow.Domain.Deliveries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventFlow.Infrastructure.Persistence.Configurations;

internal sealed class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.ToTable("deliveries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.EventId).IsRequired();
        builder.Property(x => x.EndpointId).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.ScheduledAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(x => x.AttemptCount).IsRequired();
        builder.HasIndex(x => new { x.TenantId, x.EventId, x.EndpointId }).IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.Status, x.ScheduledAt });
    }
}
