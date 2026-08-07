using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;
        private readonly IBookingRepository _bookingRepository;



        public PaymentService(
            IPaymentRepository repository,
            IBookingRepository bookingRepository)
        {
            _repository = repository;
            _bookingRepository = bookingRepository;
        }



        // Get all payments
        public async Task<IEnumerable<Payment>>
            GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }



        // Get payment details
        public async Task<Payment?>
            GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }



        // Get booking payment
        public async Task<Payment?>
            GetByBookingIdAsync(
                int bookingId)
        {
            return await _repository
                .GetByBookingIdAsync(bookingId);
        }



        // Create payment
        public async Task AddAsync(
            Payment payment)
        {

            bool bookingExists =
                await _bookingRepository
                .ExistsAsync(payment.BookingId);


            if (!bookingExists)
            {
                throw new Exception(
                    "Booking not found");
            }



            payment.PaymentStatus = "Pending";

            payment.PaymentDate =
                DateTime.Now;


            await _repository.AddAsync(payment);
        }



        // Update payment
        public async Task UpdateAsync(
            Payment payment)
        {
            await _repository.UpdateAsync(payment);
        }



        // Update status
        public async Task UpdateStatusAsync(
            int paymentId,
            string status)
        {

            bool exists =
                await _repository
                .ExistsAsync(paymentId);


            if (!exists)
            {
                throw new Exception(
                    "Payment not found");
            }


            await _repository
                .UpdateStatusAsync(
                    paymentId,
                    status);
        }



        // Complete payment
        public async Task CompleteAsync(
            int paymentId)
        {

            bool exists =
                await _repository
                .ExistsAsync(paymentId);


            if (!exists)
            {
                throw new Exception(
                    "Payment not found");
            }


            await _repository
                .CompleteAsync(paymentId);
        }



        // Refund payment
        public async Task RefundAsync(
            int paymentId)
        {

            bool exists =
                await _repository
                .ExistsAsync(paymentId);


            if (!exists)
            {
                throw new Exception(
                    "Payment not found");
            }


            await _repository
                .RefundAsync(paymentId);
        }



        // Payment completed check
        public async Task<bool>
            IsPaymentCompletedAsync(
                int bookingId)
        {
            return await _repository
                .IsPaymentCompletedAsync(
                    bookingId);
        }



        // Customer payment history
        public async Task<IEnumerable<Payment>>
            GetPaymentHistoryAsync(
                int customerId)
        {
            return await _repository
                .GetPaymentHistoryAsync(customerId);
        }
    }
}