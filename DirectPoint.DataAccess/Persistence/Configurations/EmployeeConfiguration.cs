using DirectPoint.DataAccess.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectPoint.DataAccess.Persistence.Configurations;

internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        //as Manager
        builder.HasMany(e => e.Reporters)
               .WithOne(e => e.Manager)
               .HasForeignKey(e => e.ManagerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Office)
               .WithMany(o => o.Employees)
               .HasForeignKey(e => e.OfficeId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
