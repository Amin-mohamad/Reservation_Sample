using ReservationSystem.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ReservationSystem.Core.Entities
{
    public class Reservation
    {
        public int Id { get; set; }

        public int ResourceId { get; set; }

        public Resource Resource { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }

        public ReservationStatus Status { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
