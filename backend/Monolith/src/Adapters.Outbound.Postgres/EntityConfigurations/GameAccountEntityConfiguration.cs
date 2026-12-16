using Core.Domain.Account;
using Core.Domain.Game;
using Core.Domain.GameAccount;
using Core.Domain.RatingUnit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

public sealed class GameAccountEntityConfiguration : IEntityTypeConfiguration<GameAccountEntity>
{
    public void Configure(EntityTypeBuilder<GameAccountEntity> builder)
    {
        builder.ToTable("game_accounts")
            .HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();
        
        builder.Property(x => x.GamePlatformAccountId)
            .HasColumnName("game_platform_account_id")
            .IsRequired();
        
        builder.HasOne<GamePlatformAccountEntity>()
            .WithMany()
            .HasForeignKey(x => x.GamePlatformAccountId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(x => x.GameId)
            .HasColumnName("game_id")
            .IsRequired();
        
        builder.HasOne<GameEntity>()
            .WithMany()
            .HasForeignKey(x => x.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(rating => rating.Rating, rating =>
        {
            rating.Property(x => x.Value)
                .HasColumnName("rating_value")
                .IsRequired();
            
            rating.Property(x => x.UnitId)
                .HasColumnName("rating_unit_id")
                .IsRequired();
            
            rating.HasOne<RatingUnitEntity>()
                .WithMany()
                .HasForeignKey(x => x.UnitId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();
        
        builder.HasIndex(x => new { x.GameId, x.GamePlatformAccountId })
            .IsUnique();
    }
}