namespace ReservationSystem.Core.Entities
{
    public class Resource
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int ResourceTypeId { get; set; }

        public ResourceType Type { get; set; }

        public int MaxConcurrentUsage { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new HashSet<Reservation>();
    }
}
