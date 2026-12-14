using Core.Domain.BoostRequest;
using Core.Domain.Customer;
using Core.Domain.Game;
using Core.Domain.RatingUnit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

internal sealed class BoostRequestEntityConfiguration : IEntityTypeConfiguration<BoostRequestEntity>
{
    public void Configure(EntityTypeBuilder<BoostRequestEntity> builder)
    {
        builder.ToTable("boost_requests")
            .HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();
        
        builder.Property(x => x.CustomerId)
            .HasColumnName("customer_id")
            .IsRequired();
        
        builder.Property(x => x.GameId)
            .HasColumnName("game_id")
            .IsRequired();
        
        builder.Property(x => x.Description)
            .HasColumnName("description")
            .IsRequired();
        
        builder.Property(x => x.RequestedAt)
            .HasColumnName("requested_at")
            .IsRequired();
        
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsOne(x => x.Price, price =>
        {
            price.Property(x => x.Amount)
                .HasColumnName("price_amount")
                .HasPrecision(19, 4)
                .IsRequired();
        });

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
        
        builder.OwnsOne(x => x.MaxCompletionDuration, duration =>
        {
            duration.Property(x => x.Value)
                .HasColumnName("max_completion_duration")
                .IsRequired();
        });
        
        builder.Navigation(x => x.RatingRange)
            .IsRequired();

        builder.Navigation(x => x.Price)
            .IsRequired();

        builder.Navigation(x => x.MaxCompletionDuration)
            .IsRequired();
        

        builder.HasOne<CustomerEntity>()
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne<GameEntity>()
            .WithMany()
            .HasForeignKey(x => x.GameId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
