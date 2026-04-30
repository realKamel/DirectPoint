using DirectPoint.DataAccess.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectPoint.DataAccess.Persistence.Configurations;

internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(e => e.BuyPrice).HasColumnType("decimal(19,0)");

        builder
        .HasOne(e => e.ProductLine)
        .WithMany(l => l.Products)
        .HasForeignKey(l => l.ProductLineId)
        .OnDelete(DeleteBehavior.SetNull);

    }
}
