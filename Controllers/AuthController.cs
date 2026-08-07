using EventParkingReservation.DTOs.Auth;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;


        public AuthController(
            IAuthService authService)
        {
            _authService = authService;
        }



        // POST: api/Auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterDto request)
        {
            try
            {
                var result =
                    await _authService
                    .RegisterAsync(request);


                return Ok(new
                {
                    message =
                    "Registration successful"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }




        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequestDto request)
        {
            try
            {
                var response =
                    await _authService
                    .LoginAsync(request);


                return Ok(response);
            }
            catch (Exception ex)
            {
                return Unauthorized(new
                {
                    message = ex.Message
                });
            }
        }




        // GET: api/Auth/check-email
        [HttpGet("check-email")]
        public async Task<IActionResult>
            CheckEmail(string email)
        {
            bool exists =
                await _authService
                .EmailExistsAsync(email);


            return Ok(new
            {
                exists
            });
        }
    }
}