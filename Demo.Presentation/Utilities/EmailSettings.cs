using System.Net;
using System.Net.Mail;

namespace Demo.Presentation.Utilities
{
    public static class EmailSettings
    {
        public static async Task SendEmail(Email email)
        {
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("hamdiyousri092@gmail.com", "pmtdlyiaspzcmddd")
            };

            var message = new MailMessage(
                "hamdiyousri092@gmail.com",
                email.To,
                email.Subject,
                email.Body
            );

            await client.SendMailAsync(message);
        }
    }
}