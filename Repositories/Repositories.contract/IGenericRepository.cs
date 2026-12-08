using Gym_Mangement_System.Entities;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Repositories.Repositories.contract
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetbyIdAsync(int id, DateTime Now, CancellationToken ct = default);
        Task<int> AddAsync(TEntity Entity, CancellationToken ct = default);
        Task<int> updateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity Entity, CancellationToken ct = default);
        Task<bool> Anyasync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<TEntity?> FirstORDefault(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
    }
}

