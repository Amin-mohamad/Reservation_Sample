using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationSystem.Core.Entities;

namespace ReservationSystem.Infrastructure.Configurations
{
    public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
    {
        public void Configure(EntityTypeBuilder<Resource> builder)
        {
            builder.ToTable("Resources");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(r => r.MaxConcurrentUsage)
                .IsRequired()
                .HasDefaultValue(1);

            builder.HasMany(r => r.Reservations)
                .WithOne(res => res.Resource)
                .HasForeignKey(res => res.ResourceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
