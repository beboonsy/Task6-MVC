using System.Net;
using System.Net.Mail;

namespace Task6.Utilities
{
    public class EmailMessage
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }

    public static class EmailSettings
    {
        public static async Task<bool> SendEmailAsync(
            EmailMessage email,
            IConfiguration configuration,
            ILogger logger)
        {
            var host = configuration["MailSettings:Host"];
            var portValue = configuration["MailSettings:Port"];
            var senderEmail = configuration["MailSettings:Email"];
            var password = configuration["MailSettings:Password"];

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(password) ||
                !int.TryParse(portValue, out var port) || port <= 0)
            {
                logger.LogWarning("Password reset email was not sent because MailSettings are incomplete.");
                return false;
            }

            try
            {
                using var client = new SmtpClient(host, port)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(senderEmail, password),
                    Timeout = 15000
                };

                using var mailMessage = new MailMessage(senderEmail, email.To, email.Subject, email.Body);
                await client.SendMailAsync(mailMessage);
                return true;
            }
            catch (SmtpException ex)
            {
                logger.LogError(ex, "SMTP server rejected the password reset email.");
                return false;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unexpected error while sending a password reset email.");
                return false;
            }
        }
    }
}
