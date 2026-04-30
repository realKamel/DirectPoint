using DirectPoint.DataAccess.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DirectPoint.DataAccess.Persistence;

public class GenericRepository<TEntity>(AppDbContext dbContext) : IGenericRepository<TEntity> where TEntity : Entity
{
    private readonly AppDbContext context = dbContext;
    public async Task<ICollection<TEntity>> GetAllAsync(CancellationToken cancellation)
    {
        return await context.Set<TEntity>()
                      .ToListAsync(cancellation);
    }

    public async Task<TEntity?> GetEntityByIdAsync(int id, CancellationToken cancellation)
    {
        return await context.Set<TEntity>()
                            .FindAsync([id], cancellation);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await context.Set<TEntity>()
                     .AddAsync(entity, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        context.Set<TEntity>()
               .Update(entity);
    }

    public void Remove(TEntity entity)
    {
        context.Set<TEntity>()
               .Remove(entity);
    }

}
