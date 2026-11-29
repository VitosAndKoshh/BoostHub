using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

public sealed class OrderConfirmationEntityConfiguration
    : IEntityTypeConfiguration<OrderConfirmationEntity>
{
    public void Configure(EntityTypeBuilder<OrderConfirmationEntity> builder)
    {
        builder.ToTable("order_confirmations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();

        builder.Property(x => x.OrderId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.BoosterConfirmedAt)
            .HasColumnName("booster_confirmed_at");

        builder.Property(x => x.CustomerConfirmedAt)
            .HasColumnName("customer_confirmed_at");

        builder.HasOne<OrderEntity>()
            .WithOne()
            .HasForeignKey<OrderConfirmationEntity>(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.OrderId)
            .IsUnique();
    }
}