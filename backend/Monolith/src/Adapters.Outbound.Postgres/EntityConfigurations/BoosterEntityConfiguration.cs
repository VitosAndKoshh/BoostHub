using Core.Domain.Account;
using Core.Domain.Booster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

internal sealed class BoosterEntityConfiguration : IEntityTypeConfiguration<BoosterEntity>
{
    public void Configure(EntityTypeBuilder<BoosterEntity> builder)
    {
        builder.ToTable("boosters")
            .HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();

        builder.Property(x => x.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.StatusChangedAt)
            .HasColumnName("status_changed_at")
            .IsRequired();
        
        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.HasIndex(x => x.AccountId)
            .IsUnique();

        builder.OwnsOne(x => x.Nickname, nickname =>
        {
            nickname.Property(x => x.Value)
                .HasColumnName("nickname")
                .IsRequired();
        });

        builder.OwnsOne(x => x.DiscordNickname, nickname =>
        {
            nickname.Property(x => x.Nickname)
                .HasColumnName("discord_nickname")
                .IsRequired();
        });

        builder.HasOne<AccountEntity>()
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}
