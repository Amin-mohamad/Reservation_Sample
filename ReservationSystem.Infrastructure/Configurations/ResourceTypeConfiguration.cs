using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationSystem.Core.Entities;

namespace ReservationSystem.Infrastructure.Configurations
{
    public class ResourceTypeConfiguration : IEntityTypeConfiguration<ResourceType>
    {
        public void Configure(EntityTypeBuilder<ResourceType> builder)
        {
            builder.ToTable("ResourceTypes");

            builder.HasKey(rt => rt.Id);

            builder.Property(rt => rt.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(rt => rt.Resources)
                .WithOne(r => r.Type)
                .HasForeignKey(r => r.ResourceTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
