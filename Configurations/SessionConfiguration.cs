using Gym_Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Mangement_System.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(T =>
                {
                    T.HasCheckConstraint("Session_CapacityCheck", "Capacity between 1 AND 25");
                    T.HasCheckConstraint("Session_StartEndDate", "EndDate>StartDate");
                });
            builder.HasOne(S => S.Trainer).
            WithMany(s => s.Sessions)
            .OnDelete(DeleteBehavior.Restrict);
             
        }
    }
}
