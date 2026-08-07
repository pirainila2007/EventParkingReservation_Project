using EventParkingReservation.DTOs.Booking;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IEventRepository _eventRepository;

        public BookingService(
            IBookingRepository bookingRepository,
            ICustomerRepository customerRepository,
            IEventRepository eventRepository)
        {
            _bookingRepository = bookingRepository;
            _customerRepository = customerRepository;
            _eventRepository = eventRepository;
        }

        public async Task<Booking> CreateBookingAsync(CreateBookingDto dto)
        {
            // Customer validation
            var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);

            if (customer == null)
            {
                throw new Exception("Customer not found.");
            }

            // Event validation
            var eventData = await _eventRepository.GetByIdAsync(dto.EventId);

            if (eventData == null)
            {
                throw new Exception("Event not found.");
            }

            var booking = new Booking
            {
                BookingNumber = GenerateBookingNumber(),
                CustomerId = dto.CustomerId,
                EventId = dto.EventId,
                BookingDate = DateTime.Now,
                TotalSeats = dto.TotalSeats,
                TotalAmount = dto.TotalAmount,
                Status = "Pending",
                PaymentStatus = "Pending"
            };

            await _bookingRepository.AddAsync(booking);

            return booking;
        }

        private string GenerateBookingNumber()
        {
            return $"BK-{DateTime.Now:yyyyMMddHHmmss}";
        }

        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await _bookingRepository.GetAllAsync();
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _bookingRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Booking>> GetByCustomerAsync(int customerId)
        {
            return await _bookingRepository.GetByCustomerAsync(customerId);
        }

        public async Task<IEnumerable<Booking>> GetByEventAsync(int eventId)
        {
            return await _bookingRepository.GetByEventAsync(eventId);
        }

        public async Task UpdateAsync(Booking booking)
        {
            await _bookingRepository.UpdateAsync(booking);
        }

        public async Task ConfirmAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
                throw new Exception("Booking not found.");

            booking.Status = "Confirmed";

            await _bookingRepository.UpdateAsync(booking);
        }

        public async Task CancelAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
                throw new Exception("Booking not found.");

            booking.Status = "Cancelled";

            await _bookingRepository.UpdateAsync(booking);
        }

        public async Task<IEnumerable<Booking>> GetHistoryAsync(int customerId)
        {
            return await _bookingRepository.GetByCustomerAsync(customerId);
        }

        public async Task DeleteAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
                throw new Exception("Booking not found.");

            await _bookingRepository.DeleteAsync(booking);
        }
    }
}