using DirectPoint.DataAccess.Persistence.Entities;

namespace DirectPoint.DataAccess.Persistence;

public interface IGenericRepository<TEntity> where TEntity : Entity
{
    Task<ICollection<TEntity>> GetAllAsync(CancellationToken cancellation);
    Task<TEntity?> GetEntityByIdAsync(int id, CancellationToken cancellation);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}
