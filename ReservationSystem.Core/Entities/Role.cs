namespace ReservationSystem.Core.Entities
{
    public class Role
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public bool CanReserve { get; set; } = true;

        public ICollection<User> Users { get; set; }
    }
}
