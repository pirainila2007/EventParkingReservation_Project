using EventParkingReservation.DTOs.Payment;

namespace EventParkingReservation.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentResponseDto>>
            GetAllAsync();

        Task<PaymentResponseDto?>
            GetByIdAsync(int id);

        Task<PaymentResponseDto>
            AddAsync(CreatePaymentDto dto);
    }
}