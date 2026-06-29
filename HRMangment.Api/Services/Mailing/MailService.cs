using MimeKit;
using MailKit.Security;
using HRMangment.Api.Settings;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace HRMangment.Api.Services.Mailing
{
    public class MailService(IOptions<MailSettings> mailSettings) : IEmailSender
    {
        private readonly MailSettings _mailSettings = mailSettings.Value;

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var Message = new MimeMessage
            {
                Sender = MailboxAddress.Parse(_mailSettings.Mail),
                Subject = subject
            };

            Message.To.Add(MailboxAddress.Parse(email));
            Message.ReplyTo.Add(MailboxAddress.Parse(_mailSettings.Mail));
            var Builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };
            Message.Body = Builder.ToMessageBody();
            using var Smtp = new MailKit.Net.Smtp.SmtpClient();

            Smtp.Connect(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            Smtp.Authenticate(_mailSettings.Mail, _mailSettings.Password);
            await Smtp.SendAsync(Message);
            Smtp.Disconnect(true);
        }
    }
}