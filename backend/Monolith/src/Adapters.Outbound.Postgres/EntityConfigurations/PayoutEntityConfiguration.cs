using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adapters.Outbound.Postgres.EntityConfigurations;

public sealed class PayoutEntityConfiguration : IEntityTypeConfiguration<PayoutEntity>
{
    public void Configure(EntityTypeBuilder<PayoutEntity> builder)
    {
        builder.ToTable("payouts")
            .HasKey(x => x.Id);
    }
}