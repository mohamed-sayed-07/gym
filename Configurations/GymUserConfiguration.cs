using Gym_Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Mangement_System.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(g => g.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(g => g.PhoneNumber).HasColumnType("varchar").HasMaxLength(11);

            builder.HasIndex(x=>x.PhoneNumber).IsUnique();
            builder.HasIndex(x=>x.Email).IsUnique();
            builder.ComplexProperty(s => s.address);
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("Email_FormatCheck", "Email like '_%@_%._%'");
                T.HasCheckConstraint("phone_FormatCheck", "Len(PhoneNumber)=11 AND (PhoneNumber like '010%' or PhoneNumber like '011%' or PhoneNumber like '012%' or PhoneNumber like '015%')");
            });


        }
    }
}
