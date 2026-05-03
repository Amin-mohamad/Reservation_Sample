using AutoMapper;
using ReservationSystem.Core.DTOs;
using ReservationSystem.Core.Entities;
using ReservationSystem.Core.Enums;
using ReservationSystem.Core.Exceptions;
using ReservationSystem.Core.Interfaces;

namespace ReservationSystem.Core.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReservationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ReservationDto> CreateReservation(int userId, CreateReservationDto dto)
        {
            var conflict = await _unitOfWork.Reservations
                .HasTimeConflict(dto.ResourceId, dto.StartTime, dto.EndTime);

            if (conflict)
                throw new Exception("This resource is already reserved in this time range");

            var activeReservations = await _unitOfWork.Reservations
                .GetActiveReservationsForUser(userId);

            if (activeReservations >= 2)
                throw new Exception("User cannot have more than 2 active reservations");

            var reservation = new Reservation
            {
                ResourceId = dto.ResourceId,
                UserId = userId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Status = ReservationStatus.Active
            };

            await _unitOfWork.Reservations.AddAsync(reservation);

            await _unitOfWork.SaveAsync();

            return _mapper.Map<ReservationDto>(reservation);
        }

        public async Task CancelReservation(int reservationId, int userId)
        {
            var reservation = await _unitOfWork.Reservations.GetByIdAsync(reservationId);

            if (reservation == null)
                throw new Exception("Reservation not found");

            if (reservation.UserId != userId)
                throw new Exception("You cannot cancel this reservation");

            if (reservation.StartTime <= DateTime.UtcNow)
                throw new Exception("Started reservations cannot be cancelled");

            reservation.Status = ReservationStatus.Cancelled;

            _unitOfWork.Reservations.Update(reservation);

            await _unitOfWork.SaveAsync();
        }

        public async Task<IEnumerable<ReservationDto>> GetUserReservations(int userId)
        {
            var reservations = await _unitOfWork.Reservations
                .FindAsync(x => x.UserId == userId);

            return _mapper.Map<IEnumerable<ReservationDto>>(reservations);
        }
        public async Task<IEnumerable<ResourceDto>> GetAvailableResources(DateTime startTime,DateTime endTime)
        {
            var resources = await _unitOfWork.Reservations
                .GetAvailableResources(startTime, endTime);

            return _mapper.Map<IEnumerable<ResourceDto>>(resources);
        }

        public async Task<IEnumerable<ReservationReportDto>> GetReport(DateTime startTime,DateTime endTime)
        {
            var reservations = await _unitOfWork.Reservations
                .GetReservationsReport(startTime, endTime);

            return reservations.Select(r => new ReservationReportDto
            {
                ResourceName = r.Resource.Name,
                UserName = r.User.UserName,
                StartTime = r.StartTime,
                EndTime = r.EndTime
            });
        }
        public async Task<List<AvailableResourceDto>> GetAvailableResourcesAsync(DateTime start, DateTime end)
        {
            if (end <= start)
                throw new BusinessException("EndTime must be greater than StartTime.");
            var res = (await _unitOfWork.Reservations.GetAvailableResources(start, end)).Select(x =>  new AvailableResourceDto()
            {
                MaxConcurrentUsage = x.MaxConcurrentUsage,
                Name = x.Name,
                ResourceId = x.ResourceTypeId,
                ResourceType = x.Type.Name
            }).ToList();
            return res;
        }
        public async Task<List<ReservationReportDto>> GetReportAsync(int resourceId, DateTime from, DateTime to)
        {
            var reservations = await _unitOfWork.Reservations.GetReservationsForResource(resourceId, from, to);

            return _mapper.Map<List<ReservationReportDto>>(reservations);
        }
    }
}
