using EventParkingReservation.DTOs.Dashboard;

namespace EventParkingReservation.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<AdminDashboardDto> GetAdminDashboardAsync();

        Task<CustomerDashboardDto> GetCustomerDashboardAsync(int customerId);
    }
}
