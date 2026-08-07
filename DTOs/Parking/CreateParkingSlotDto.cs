using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.ParkingReservation
{
    public class CreateParkingReservationDto
    {
        public int BookingId { get; set; }

        public int ParkingSlotId { get; set; }

        public string VehicleNumber { get; set; } = string.Empty;
    }
}