using Demo.Presentation.Settings;
using Demo.Presentation.Utilities;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Demo.Presentation.Helper
{
    public class MailService(IOptions<MailSettings> _options) : IMailService
    {
        public async Task Send(Email email)
        {
            var mail = new MimeMessage
            {
                Subject = email.Subject,

                From = { new MailboxAddress(_options.Value.DisplayName, _options.Value.Email) },

                To = { MailboxAddress.Parse(email.To) }
            };


            var builder = new BodyBuilder
            {
                TextBody = email.Body
            };

            mail.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync(_options.Value.Host, _options.Value.Port, SecureSocketOptions.StartTls);

                await smtp.AuthenticateAsync(_options.Value.Email, _options.Value.Password);

                await smtp.SendAsync(mail);
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }


    //public class MailService(IOptions<MailSettings> _options) : IMailService
    //{
    //    public async Task Send(Email email)
    //    {
    //        var mail = new MimeMessage
    //        {
    //            Sender = MailboxAddress.Parse(_options.Value.Email),
    //            Subject = email.Subject,
    //        };
    //        mail.To.Add(MailboxAddress.Parse(email.To));
    //        mail.From.Add(new MailboxAddress(_options.Value.DisplayName, _options.Value.Email));
    //        var builder = new BodyBuilder()
    //        {
    //            TextBody = email.Body
    //        };

    //        mail.Body = builder.ToMessageBody();
    //        using var smtp = new SmtpClient();
    //        await smtp.ConnectAsync(_options.Value.Host, _options.Value.Port, SecureSocketOptions.StartTls);
    //        await smtp.AuthenticateAsync(_options.Value.Email, _options.Value.password);
    //        await smtp.SendAsync(mail);
    //        await smtp.DisconnectAsync(true);
    //    }
    //}
}
