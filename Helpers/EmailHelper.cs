using System.Net;
using System.Net.Mail;

namespace EventParkingReservation.Helpers
{
    public class EmailHelper
    {

        private readonly IConfiguration _configuration;


        public EmailHelper(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }



        public async Task SendEmail(
            string toEmail,
            string subject,
            string body)
        {


            var smtpClient =
            new SmtpClient(
                _configuration["EmailSettings:SmtpServer"])
            {

                Port =
                int.Parse(
                _configuration["EmailSettings:Port"]!),


                Credentials =
                new NetworkCredential(

                _configuration["EmailSettings:Username"],

                _configuration["EmailSettings:Password"]

                ),


                EnableSsl = true

            };



            var mail =
            new MailMessage
            {

                From =
                new MailAddress(
                _configuration["EmailSettings:Username"]!),


                Subject = subject,


                Body = body,


                IsBodyHtml = true

            };



            mail.To.Add(toEmail);



            await smtpClient.SendMailAsync(mail);

        }

    }
}