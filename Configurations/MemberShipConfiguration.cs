using Gym_Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Mangement_System.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(x=>x.Id);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.HasOne(ms => ms.Plan)
                .WithMany(ms => ms.PlanSubscriptions)
                .HasForeignKey(ms => ms.PlanID).
                OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.member)
                .WithMany(ms => ms.MemberSubscriptions)
                .HasForeignKey(ms => ms.memberId).
                OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.Status);
        }
    }
}
