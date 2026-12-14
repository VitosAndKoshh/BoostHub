using Core.Domain.BoostSession;
using Core.Domain.RatingUnit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

internal sealed class BoostSnapshotEntityConfiguration : IEntityTypeConfiguration<BoostSnapshotEntity>
{
    public void Configure(EntityTypeBuilder<BoostSnapshotEntity> builder)
    {
        builder.ToTable("boost_snapshots")
            .HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();
        
        builder.Property(x => x.SessionId)
            .HasColumnName("session_id")
            .IsRequired();
        
        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.OwnsOne(x => x.Rating, rating =>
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

        builder.HasOne<BoostSessionEntity>()
            .WithMany()
            .HasForeignKey(x => x.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
