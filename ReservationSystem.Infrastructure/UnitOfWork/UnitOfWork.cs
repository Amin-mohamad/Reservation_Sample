using ReservationSystem.Core.Entities;
using ReservationSystem.Core.Interfaces;
using ReservationSystem.Infrastructure.Data;
using ReservationSystem.Infrastructure.Repositories;

namespace ReservationSystem.Infrastructure.UnitOfWork
{
    //Repository strategy : with uof can use all repo in once and use one di(IUnitOfWork) in EveryWhere
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<User> Users { get; }

        public IGenericRepository<Resource> Resources { get; }

        public IGenericRepository<ResourceType> ResourceTypes { get; }

        public IReservationRepository Reservations { get; }
        public IGenericRepository<Role> Roles { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Users = new GenericRepository<User>(context);
            Resources = new GenericRepository<Resource>(context);
            ResourceTypes = new GenericRepository<ResourceType>(context);
            Reservations = new ReservationRepository(context);
            Roles = new GenericRepository<Role>(context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
