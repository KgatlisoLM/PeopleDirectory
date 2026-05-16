
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace PeopleDirectory.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendRecordChangedEmailAsync(string subject, string body)
        {
            var sendEmails = bool.TryParse(_configuration["Smtp:SendEmails"], out var enabled) && enabled;

            if (!sendEmails)
            {
                _logger.LogInformation("Email sending disabled. Subject: {Subject}. Body: {Body}", subject, body);
                await Task.CompletedTask;
                return;
            }

            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(_configuration["Smtp:From"]));
            //message.To.Add(MailboxAddress.Parse("mark@bluegrassdigital.com"));
            message.To.Add(MailboxAddress.Parse("kgatliso.matema@outlook.com"));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _configuration["Smtp:Host"],
                int.Parse(_configuration["Smtp:Port"] ?? "587"),
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _configuration["Smtp:Username"],
                _configuration["Smtp:Password"]);

            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}
