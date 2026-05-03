using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ReservationSystem.Core.DTOs;
using ReservationSystem.Core.Entities;
using ReservationSystem.Core.Interfaces;
using ReservationSystem.Infrastructure.Data;

namespace ReservationSystem.Infrastructure.Repositories
{
    public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
    {
        public ReservationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> HasTimeConflict(int resourceId, DateTime start, DateTime end)
        {
            return await _context.Reservations
                .AnyAsync(r =>
                    r.ResourceId == resourceId &&
                    r.Status == Core.Enums.ReservationStatus.Active &&
                    start < r.EndTime &&
                    end > r.StartTime);
        }

        public async Task<int> GetActiveReservationsForUser(int userId)
        {
            return await _context.Reservations
                .CountAsync(r =>
                    r.UserId == userId &&
                    r.Status == Core.Enums.ReservationStatus.Active &&
                    r.EndTime > DateTime.UtcNow);
        }
        public async Task<IEnumerable<Resource>> GetAvailableResources(DateTime startTime,DateTime endTime)
        {
            return await _context.Resources
                .FromSqlRaw(
                    "EXEC GetAvailableResources @StartTime, @EndTime",
                    new SqlParameter("@StartTime", startTime),
                    new SqlParameter("@EndTime", endTime))
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetReservationsReport(DateTime startTime,DateTime endTime)
        {
            return await _context.Reservations
                .Include(r => r.Resource)
                .Include(r => r.User)
                .Where(r =>
                    r.StartTime >= startTime &&
                    r.EndTime <= endTime)
                .ToListAsync();
        }
        public async Task<List<Reservation>> GetReservationsForResource(int resourceId,DateTime from,DateTime to)
        {
            return await _context.Reservations
                .Where(r =>
                    r.ResourceId == resourceId &&
                    r.StartTime >= from &&
                    r.EndTime <= to)
                .Include(r => r.User)
                .ToListAsync();
        }
        public async Task<List<AvailableResourceDto>> GetAvailableResourcesAsync(DateTime start, DateTime end)
        {
            string sql = "EXEC GetAvailableResources @StartTime = {0}, @EndTime = {1}";

            return await _context
                .AvailableResourceDtos
                .FromSqlRaw(sql, start, end)
                .ToListAsync();
        }

    }
}
