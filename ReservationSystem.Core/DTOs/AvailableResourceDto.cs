namespace ReservationSystem.Core.DTOs
{
    public class AvailableResourceDto
    {
        public int ResourceId { get; set; }
        public string? Name { get; set; }
        public string? ResourceType { get; set; }
        public int MaxConcurrentUsage { get; set; }
    }
}
