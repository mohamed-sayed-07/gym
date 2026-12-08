using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Repositories
{
    public class MemberShipRepository : GenericRepository<Membership> ,IMembershipRepository
    {
        private GymDbContext _dbcontext;
        public MemberShipRepository(GymDbContext dbcontext):base(dbcontext)
        {
            _dbcontext=dbcontext;
        }

        public async Task<IEnumerable<Membership>> GetAllMemberShipWithMemberAndPlans(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            if (predicate is null)
            {
                return await _dbcontext.memberShips.Include(M => M.member).Include(M => M.Plan).ToListAsync(ct);
            }
            else
            {
                return await _dbcontext.memberShips.Include(M => M.member).Include(M => M.Plan).Where(predicate).ToListAsync(ct);

            }
        }
    }
}
