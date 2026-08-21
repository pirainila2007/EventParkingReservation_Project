using EventParkingReservation.DTOs.Seat;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class SeatService : ISeatService
    {
        private readonly ISeatRepository _repository;

        public SeatService(
            ISeatRepository repository)
        {
            _repository = repository;
        }


        // ==========================================
        // Get Seats By Event
        // ==========================================

        public async Task<IEnumerable<SeatResponseDto>>
            GetByEventIdAsync(int eventId)
        {
            var seats =
                await _repository
                    .GetByEventIdAsync(eventId);

            return seats.Select(MapToResponse);
        }


        // ==========================================
        // Get Seat By Id
        // ==========================================

        public async Task<SeatResponseDto?>
            GetByIdAsync(int seatId)
        {
            var seat =
                await _repository
                    .GetByIdAsync(seatId);

            if (seat == null)
            {
                return null;
            }

            return MapToResponse(seat);
        }


        // ==========================================
        // Create Seat
        // ==========================================

        public async Task<SeatResponseDto>
            AddAsync(CreateSeatDto dto)
        {
            // Check event exists
            var eventData =
                await _repository
                    .GetEventByIdAsync(dto.EventId);

            if (eventData == null)
            {
                throw new InvalidOperationException(
                    "Event not found");
            }


            // Check duplicate seat number
            bool duplicate =
                await _repository
                    .SeatNumberExistsAsync(
                        dto.EventId,
                        dto.SeatNumber);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Seat number already exists for this event");
            }


            // Check event capacity
            int currentSeatCount =
                await _repository
                    .CountByEventAsync(dto.EventId);

            if (currentSeatCount >= eventData.Capacity)
            {
                throw new InvalidOperationException(
                    "Event seat capacity has been reached");
            }


            var seat = new Seat
            {
                EventId = dto.EventId,

                SeatNumber =
                    dto.SeatNumber.Trim(),

                SeatType =
                    dto.SeatType.Trim(),

                Price = dto.Price,

                Status = "Available"
            };


            await _repository.AddAsync(seat);


            return MapToResponse(seat);
        }


        // ==========================================
        // Update Seat
        // ==========================================

        public async Task<SeatResponseDto>
            UpdateAsync(
                int seatId,
                UpdateSeatDto dto)
        {
            var seat =
                await _repository
                    .GetByIdAsync(seatId);

            if (seat == null)
            {
                throw new KeyNotFoundException(
                    "Seat not found");
            }


            // Booked seat cannot be modified
            bool hasBooking =
                await _repository
                    .HasBookingsAsync(seatId);

            if (hasBooking)
            {
                throw new InvalidOperationException(
                    "Booked seat cannot be modified");
            }


            // Check duplicate seat number
            bool duplicate =
                await _repository
                    .SeatNumberExistsAsync(
                        seat.EventId,
                        dto.SeatNumber,
                        seatId);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Seat number already exists for this event");
            }


            seat.SeatNumber =
                dto.SeatNumber.Trim();

            seat.SeatType =
                dto.SeatType.Trim();

            seat.Price = dto.Price;


            await _repository.UpdateAsync(seat);


            return MapToResponse(seat);
        }


        // ==========================================
        // Delete Seat
        // ==========================================

        public async Task DeleteAsync(int seatId)
        {
            var seat =
                await _repository
                    .GetByIdAsync(seatId);

            if (seat == null)
            {
                throw new KeyNotFoundException(
                    "Seat not found");
            }


            bool hasBooking =
                await _repository
                    .HasBookingsAsync(seatId);

            if (hasBooking)
            {
                throw new InvalidOperationException(
                    "Booked seat cannot be deleted");
            }


            await _repository.DeleteAsync(seat);
        }


        // ==========================================
        // Mapping
        // ==========================================

        private static SeatResponseDto
            MapToResponse(Seat seat)
        {
            return new SeatResponseDto
            {
                SeatId = seat.SeatId,
                EventId = seat.EventId,
                SeatNumber = seat.SeatNumber,
                SeatType = seat.SeatType,
                Price = seat.Price,
                Status = seat.Status
            };
        }
    }
}