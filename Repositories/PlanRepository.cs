using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Microsoft.EntityFrameworkCore;

namespace Gym_Mangement_System.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        public PlanRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        private GymDbContext _dbcontext { get; }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _dbcontext.Plans.AsNoTracking().ToListAsync(ct);
            return plans;
        }

        public async Task<Plan?> GetplanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }

}
