using DirectPoint.DataAccess.Persistence.Entities;

namespace DirectPoint.DataAccess.Persistence;

public interface IUnitOfWork
{
    IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : Entity;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
