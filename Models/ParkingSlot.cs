using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventParkingReservation.Models
{
    public class ParkingSlot
    {

        [Key]
        public int ParkingSlotId { get; set; }



        public int EventId { get; set; }



        public string SlotNumber { get; set; }



        public string VehicleType { get; set; }
        // Car / Bike



        [Column(TypeName = "decimal(18,2)")]
        public decimal Fee { get; set; }



        public string Status { get; set; }
            = "Available";



        // Navigation

        public Event Event { get; set; }



        public ICollection<ParkingReservation>
            ParkingReservations
        { get; set; }
            = new List<ParkingReservation>();
    }
}
