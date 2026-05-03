namespace ReservationSystem.Core.DTOs
{
    public class ResourceDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public int MaxConcurrentUsage { get; set; }
    }
}
