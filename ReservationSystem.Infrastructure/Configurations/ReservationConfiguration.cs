using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationSystem.Core.Entities;
using ReservationSystem.Core.Enums;

namespace ReservationSystem.Infrastructure.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.StartTime)
                .IsRequired();

            builder.Property(r => r.EndTime)
                .IsRequired();

            builder.Property(r => r.Status)
                .IsRequired()
                .HasConversion<int>(); 

            builder.Property(r => r.RowVersion)
                .IsRowVersion()
                .IsRequired();

            builder.HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Resource)
                .WithMany(re => re.Reservations)
                .HasForeignKey(r => r.ResourceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
