using EventParkingReservation.DTOs.Auth;

namespace EventParkingReservation.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(
            LoginRequestDto request);

        Task<bool> RegisterAsync(
            RegisterDto request);

        Task<bool> EmailExistsAsync(
            string email);
    }
}