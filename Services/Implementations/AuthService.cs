using EventParkingReservation.DTOs.Auth;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace EventParkingReservation.Services.Implementations
{
    public class AuthService : IAuthService
    {

        private readonly IAuthRepository _repository;
        private readonly IConfiguration _configuration;


        public AuthService(
            IAuthRepository repository,
            IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }



        // ============================================
        // Register Customer
        // ============================================
        public async Task<bool> RegisterAsync(
            RegisterDto request)
        {

            bool exists =
                await _repository
                .EmailExistsAsync(request.Email);



            if (exists)
            {
                throw new Exception(
                    "Email already exists");
            }



            var customer = new Customer
            {
                Name = request.FullName,

                Email = request.Email,

                PhoneNumber = request.Phone,

                PasswordHash =
                BCrypt.Net.BCrypt
                .HashPassword(request.Password),


                Role = "Customer",

                Status = "Active"
            };



            await _repository
                .RegisterAsync(customer);



            return true;
        }





        // ============================================
        // Login
        // ============================================
        public async Task<LoginResponseDto> LoginAsync(
            LoginRequestDto request)
        {


            var customer =
                await _repository
                .GetByEmailAsync(request.Email);



            if (customer == null)
            {
                throw new Exception(
                    "Invalid email or password");
            }





            bool passwordValid =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    customer.PasswordHash);



            if (!passwordValid)
            {
                throw new Exception(
                    "Invalid email or password");
            }




            string token =
                GenerateJwtToken(customer);



            return new LoginResponseDto
            {

                CustomerId =
                customer.CustomerId,


                FullName =
                customer.Name,


                Email =
                customer.Email,


                Role =
                customer.Role,


                Token =
                token,


                Expiration =
                DateTime.Now.AddHours(2)

            };

        }





        // ============================================
        // Check Email Exists
        // ============================================
        public async Task<bool> EmailExistsAsync(
            string email)
        {

            return await _repository
                .EmailExistsAsync(email);

        }





        // ============================================
        // Generate JWT Token
        // ============================================
        private string GenerateJwtToken(
            Customer customer)
        {


            var claims = new[]
            {

                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    customer.CustomerId.ToString()),



                new Claim(
                    JwtRegisteredClaimNames.Email,
                    customer.Email),



                new Claim(
                    ClaimTypes.Name,
                    customer.Name),



                // IMPORTANT
                // Database Role
                new Claim(
                    ClaimTypes.Role,
                    customer.Role)

            };




            var key = new SymmetricSecurityKey(
     Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)); ;




            var credentials =
                new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);




            var token =
                new JwtSecurityToken(

                issuer:
                _configuration["Jwt:Issuer"],


                audience:
                _configuration["Jwt:Audience"],


                claims:
                claims,


                expires:
                DateTime.Now.AddHours(2),


                signingCredentials:
                credentials
                );



            return new JwtSecurityTokenHandler()
                .WriteToken(token);

        }

    }
}