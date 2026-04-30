using DirectPoint.DataAccess.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectPoint.DataAccess.Persistence.Configurations;

internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {

        builder.Property(c => c.CreditLimit)
               .HasPrecision(19, 0);

        builder.HasMany(c => c.Orders)
               .WithOne(o => o.Customer)
               .HasForeignKey(o => o.CustomerId);

        builder.HasMany(c => c.Payments)
               .WithOne(p => p.Customer)
               .HasForeignKey(p => p.CustomerId);
    }
}
