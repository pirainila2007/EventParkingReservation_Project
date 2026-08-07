using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EventParkingReservation.Helpers
{
    public class JwtTokenGenerator
    {

        private readonly IConfiguration _configuration;


        public JwtTokenGenerator(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }



        public string GenerateToken(
            int customerId,
            string email,
            string role)
        {


            var claims = new[]
            {

                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    customerId.ToString()),


                new Claim(
                    JwtRegisteredClaimNames.Email,
                    email),


                new Claim(
                    ClaimTypes.Role,
                    role)

            };



            var key =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                ));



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
                DateTime.Now.AddMinutes(
                    Convert.ToDouble(
                    _configuration["Jwt:DurationInMinutes"]
                    )),


                signingCredentials:
                credentials
            );



            return new JwtSecurityTokenHandler()
                .WriteToken(token);

        }

    }
}