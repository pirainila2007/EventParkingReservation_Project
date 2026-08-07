namespace EventParkingReservation.DTOs.Parking
{
    public class ParkingSlotDto
    {
        public int ParkingSlotId { get; set; }

        public int EventId { get; set; }

        public string SlotNumber { get; set; } = string.Empty;

        public bool IsReserved { get; set; }
    }
}