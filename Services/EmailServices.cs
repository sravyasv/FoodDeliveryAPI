using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using FoodDeliveryAPI.Services.Interfaces;

namespace FoodDeliveryAPI.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var senderName = _configuration["EmailSettings:SenderName"]!;
            var senderEmail = _configuration["EmailSettings:SenderEmail"]!;
            var host = _configuration["EmailSettings:Host"]!;
            var port = int.Parse(_configuration["EmailSettings:Port"]!);
            var appPassword = _configuration["EmailSettings:AppPassword"]!;

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(senderName, senderEmail));

            message.To.Add(MailboxAddress.Parse(toEmail));

            message.Subject = subject;

            message.Body = new TextPart("html")
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                host,
                port,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                senderEmail,
                appPassword);

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }
    }
}
