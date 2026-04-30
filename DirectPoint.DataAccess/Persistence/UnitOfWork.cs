using DirectPoint.DataAccess.Persistence.Entities;

namespace DirectPoint.DataAccess.Persistence;

public class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    private readonly AppDbContext context = dbContext;
    private readonly Dictionary<Type, object> repositories = [];

    public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : Entity
    {
        if (repositories.TryGetValue(typeof(TEntity), out var repository))
        {
            return (IGenericRepository<TEntity>)repository;
        }
        repositories.Add(typeof(TEntity), new GenericRepository<TEntity>(context));
        return (IGenericRepository<TEntity>)repositories[typeof(TEntity)];
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }
}
