using Core.Domain.Account;
using Core.Domain.GamePlatform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

internal sealed class GamePlatformAccountEntityConfiguration : IEntityTypeConfiguration<GamePlatformAccountEntity>
{
    public void Configure(EntityTypeBuilder<GamePlatformAccountEntity> builder)
    {
        builder.ToTable("game_platform_accounts")
            .HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();

        builder.Property(x => x.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(x => x.GamePlatformId)
            .HasColumnName("game_platform_id")
            .IsRequired();

        builder.Property(x => x.PlatformAccountId)
            .HasColumnName("platform_account_id")
            .IsRequired();
        
        builder.HasOne<AccountEntity>()
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<GamePlatformEntity>()
            .WithMany()
            .HasForeignKey(x => x.GamePlatformId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.GamePlatformId, PlatformUserId = x.PlatformAccountId })
            .IsUnique();

        builder.HasAlternateKey(x => new { x.AccountId, x.Id });
    }
}
