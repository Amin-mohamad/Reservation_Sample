using ReservationSystem.Core.Enums;

namespace ReservationSystem.Core.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public int ResourceId { get; set; }
        public string? ResourceName { get; set; }
        public string? ResourceType { get; set; } // اگر لازم دارید
        public int UserId { get; set; }
        public string? UserName { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public ReservationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
