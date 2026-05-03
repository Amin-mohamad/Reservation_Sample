using ReservationSystem.Core.Entities;

namespace ReservationSystem.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<User> Users { get; }

        IGenericRepository<Resource> Resources { get; }

        IGenericRepository<ResourceType> ResourceTypes { get; }

        IReservationRepository Reservations { get; }
        IGenericRepository<Role> Roles { get; }

        Task<int> SaveAsync();
    }
}
