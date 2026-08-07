using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.Models
{
    public class ParkingReservation
    {

        [Key]
        public int ParkingReservationId { get; set; }



        public int BookingId { get; set; }



        public int ParkingSlotId { get; set; }



        public string VehicleNumber { get; set; }



        public DateTime ReservedDate { get; set; }
            = DateTime.Now;



        public string Status { get; set; }
            = "Reserved";



        // Navigation

        public Booking Booking { get; set; }


        public ParkingSlot ParkingSlot { get; set; }

    }
}