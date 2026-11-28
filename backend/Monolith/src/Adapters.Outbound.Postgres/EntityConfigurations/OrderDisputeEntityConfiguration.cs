
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

public sealed class OrderDisputeEntityConfiguration
    : IEntityTypeConfiguration<OrderDisputeEntity>
{
    public void Configure(EntityTypeBuilder<OrderDisputeEntity> builder)
    {
        builder.ToTable("order_disputes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.Property(x => x.InitiatedByAccountId)
            .HasColumnName("initiated_by_account_id")
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasColumnName("reason")
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.ResolvedAt)
            .HasColumnName("resolved_at");

        builder.Property(x => x.ResolvedByAccountId)
            .HasColumnName("resolved_by_account_id");

        builder.Property(x => x.Resolution)
            .HasColumnName("resolution")
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.HasOne<OrderEntity>()
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AccountEntity>()
            .WithMany()
            .HasForeignKey(x => x.InitiatedByAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AccountEntity>()
            .WithMany()
            .HasForeignKey(x => x.ResolvedByAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.OrderId);

        builder.HasIndex(x => x.Status);

        // Only one pending dispute per order.
        builder.HasIndex(x => x.OrderId)
            .IsUnique()
            .HasFilter("\"status\" = 'Pending'");
    }
}
