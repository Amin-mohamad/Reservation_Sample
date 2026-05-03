using ReservationSystem.Core.Entities;

namespace ReservationSystem.Core.Interfaces
{
    public interface IReservationRepository : IGenericRepository<Reservation>
    {
        Task<bool> HasTimeConflict(int resourceId, DateTime start, DateTime end);

        Task<int> GetActiveReservationsForUser(int userId);
        Task<List<Reservation>> GetReservationsForResource(int resourceId, DateTime from, DateTime to);
        Task<IEnumerable<Resource>> GetAvailableResources(DateTime startTime,DateTime endTime);
        Task<IEnumerable<Reservation>> GetReservationsReport(DateTime startTime,DateTime endTime);

    }
}
