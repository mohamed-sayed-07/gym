using Gym_Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym_Mangement_System.Contexts
{
    public class GymDbContext:DbContext    {
     public GymDbContext(DbContextOptions options) : base(options)
        {
        }

         protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Member>members { get; set; }
        public DbSet<Plan>Plans { get; set; }
        public DbSet<Session>Sessions { get; set; }
        public DbSet<Membership>memberShips { get; set; }
        public DbSet<Trainer>Trainers { get; set; }
    }
}
