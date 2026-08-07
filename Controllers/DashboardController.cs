using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET: api/Dashboard/admin
        // BRD Section 5.2 — Administrator Dashboard stats.
        [HttpGet("admin")]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var result = await _dashboardService.GetAdminDashboardAsync();
            return Ok(result);
        }

        // GET: api/Dashboard/customer/{customerId}
        // BRD Section 5.1 — Customer Dashboard.
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetCustomerDashboard(int customerId)
        {
            var result = await _dashboardService.GetCustomerDashboardAsync(customerId);
            return Ok(result);
        }
    }
}
