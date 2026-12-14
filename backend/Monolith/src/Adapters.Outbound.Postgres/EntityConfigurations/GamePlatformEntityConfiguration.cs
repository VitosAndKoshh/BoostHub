using Core.Domain.GamePlatform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

public sealed class GamePlatformEntityConfiguration : IEntityTypeConfiguration<GamePlatformEntity>
{
    public void Configure(EntityTypeBuilder<GamePlatformEntity> builder)
    {
        builder.ToTable("game_platforms")
            .HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();
        
        builder.Property(x => x.Name)
            .HasColumnName("platform")
            .IsRequired();
        
        builder.Property(x => x.Code)
            .HasColumnName("code")
            .IsRequired();       
        
        builder.HasIndex(x => x.Code)
            .IsUnique();
    }
}