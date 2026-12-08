
using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace Gym_Mangement_System.Repositories
{
    public class MemberRepository : GenericRepository<Member> ,IMemberRepository
    {
        private  readonly GymDbContext _dbcontext;

        public MemberRepository(GymDbContext dbcontext) : base(dbcontext) 
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Set<Member>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id,DateTime Now, CancellationToken ct = default)
        {
        return await  
                _dbcontext.Set<Member>().AsNoTracking()
                .Include(m => m.MemberSubscriptions.
                Where(ms=>ms.EndDate> Now).
                OrderBy(ms=>ms.StartDate).Take(1)).
                ThenInclude(p=>p.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct=default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
        public async Task<int> addAsync(Member member, CancellationToken ct = default)
        {
            _dbcontext.members.Add(member);
            return await SaveAsync(ct);

        }

        public async Task<bool> Anyasync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.members.AnyAsync(predicate, ct);
        }
    }
}
