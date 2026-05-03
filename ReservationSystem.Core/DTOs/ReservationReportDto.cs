namespace ReservationSystem.Core.DTOs
{
    public class ReservationReportDto
    {
        public string? ResourceName { get; set; }
        public string? ResourceType { get; set; }
        public string? UserName { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
