using Microsoft.EntityFrameworkCore;
using ReservationSystem.Core.DTOs;
using ReservationSystem.Core.Entities;
using ReservationSystem.Infrastructure.Configurations;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ReservationSystem.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<ResourceType> ResourceTypes { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<AvailableResourceDto> AvailableResourceDtos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AvailableResourceDto>().HasNoKey();
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationConfiguration());
            modelBuilder.Entity<ResourceType>().HasData(
            new ResourceType { Id = 1, Name = "Room" },
            new ResourceType { Id = 2, Name = "Equipment" }
            );

        }
    }
}
