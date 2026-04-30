using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DirectPoint.DataAccess.Persistence;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
        .UseSqlServer("Server=.;Database=DirectPointDb;TrustServerCertificate=true;Encrypt=True;Integrated Security=True");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
