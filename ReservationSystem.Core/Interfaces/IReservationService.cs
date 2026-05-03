using ReservationSystem.Core.DTOs;

namespace ReservationSystem.Core.Interfaces
{
    public interface IReservationService
    {
        Task<ReservationDto> CreateReservation(int userId, CreateReservationDto dto);

        Task CancelReservation(int reservationId, int userId);

        Task<IEnumerable<ReservationDto>> GetUserReservations(int userId);
        Task<IEnumerable<ResourceDto>> GetAvailableResources(DateTime startTime,DateTime endTime);
        Task<IEnumerable<ReservationReportDto>> GetReport(DateTime startTime,DateTime endTime);
        Task<List<ReservationReportDto>> GetReportAsync(int resourceId, DateTime from, DateTime to);


    }
}
