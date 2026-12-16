using Core.Domain.BoostSession;
using Core.Domain.Order;
using Core.Domain.RatingUnit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

public sealed class BoostSessionEntityConfiguration : IEntityTypeConfiguration<BoostSessionEntity>
{
    public void Configure(EntityTypeBuilder<BoostSessionEntity> builder)
    {
        builder.ToTable("boost_sessions")
            .HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();
        
        builder.Property(x => x.OrderId)
            .HasColumnName("order_id")
            .IsRequired();
        
        builder.OwnsOne(x => x.RatingRange, rating =>
        {
            rating.OwnsOne(x => x.Start, start =>
            {
                start.Property(x => x.Value)
                    .HasColumnName("rating_start_value")
                    .IsRequired();

                start.Property(x => x.UnitId)
                    .HasColumnName("rating_start_unit_id")
                    .IsRequired();
                
                start.HasOne<RatingUnitEntity>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            rating.OwnsOne(x => x.End, end =>
            {
                end.Property(x => x.Value)
                    .HasColumnName("rating_end_value")
                    .IsRequired();

                end.Property(x => x.UnitId)
                    .HasColumnName("rating_end_unit_id")
                    .IsRequired();
                
                end.HasOne<RatingUnitEntity>()
                    .WithMany()
                    .HasForeignKey(x => x.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            
            rating.Navigation(x => x.Start).IsRequired();
            rating.Navigation(x => x.End).IsRequired();
        });
        
        builder.Property(x => x.StartedAt)
            .HasColumnName("started_at")
            .IsRequired();
        
        builder.HasOne<OrderEntity>()
            .WithOne()
            .HasForeignKey<BoostSessionEntity>(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(x => x.OrderId)
            .IsUnique();
    }
}