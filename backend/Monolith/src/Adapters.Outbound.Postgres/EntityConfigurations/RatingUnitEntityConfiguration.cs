using Core.Domain.RatingUnit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

public sealed class RatingUnitEntityConfiguration : IEntityTypeConfiguration<RatingUnitEntity>
{
    public void Configure(EntityTypeBuilder<RatingUnitEntity> builder)
    {
        builder.ToTable("rating_units")
            .HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever()
            .IsRequired();
        
        builder.Property(x => x.Name)
            .HasColumnName("name")
            .IsRequired();       
    }
}