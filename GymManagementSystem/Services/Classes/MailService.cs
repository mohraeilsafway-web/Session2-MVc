using GymManagementSystem.MailHelpers;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Accounts;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GymManagementSystem.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _mailSettings;
        private readonly IHostEnvironment _env;

        public MailService(IOptions<MailSettings> options, IHostEnvironment env)
        {
            _mailSettings = options.Value;
            _env = env;
        }

        public async Task SendEmail(Email email)
        {
            var mail = new MimeMessage { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            using var smtp = new SmtpClient();

            if (_env.IsDevelopment())
            {
                smtp.CheckCertificateRevocation = false;
            }

            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}