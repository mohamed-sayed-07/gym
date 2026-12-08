using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext _dbContext;

        public GenericRepository(GymDbContext DbContext) 
        {
            _dbContext = DbContext;
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
           return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<TEntity?> GetbyIdAsync(int id, DateTime Now, CancellationToken ct = default)
        {
         return await _dbContext.Set<TEntity>().AsNoTracking().FirstAsync(e => e.Id == id, ct);
        }

        public Task<int> AddAsync(TEntity Entity, CancellationToken ct = default)
        {
           _dbContext.Set<TEntity>().Add(Entity);
            return SaveAsync(ct);
        }
        public async Task<int> updateAsync(CancellationToken ct = default)
        {
           return await  SaveAsync(ct);
        }
        public async Task<int> DeleteAsync(TEntity Entity, CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Remove(Entity);
            return await SaveAsync(ct);
        }
        public async Task<bool> Anyasync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
           return await _dbContext.Set<TEntity>().AnyAsync(predicate, ct);
        }
        public async Task<TEntity?> FirstORDefault(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
          return await _dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate, ct);
        }  
    }
}
