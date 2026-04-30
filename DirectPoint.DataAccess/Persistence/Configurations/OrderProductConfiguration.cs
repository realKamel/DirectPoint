using DirectPoint.DataAccess.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectPoint.DataAccess.Persistence.Configurations;

internal class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct>
{
    public void Configure(EntityTypeBuilder<OrderProduct> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PriceEach)
               .HasPrecision(19, 0);

        builder.HasOne(op => op.Product)
               .WithMany(p => p.Orders)
               .HasForeignKey(op => op.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(op => op.Order)
               .WithMany(o => o.Products)
               .HasForeignKey(op => op.OrderId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
