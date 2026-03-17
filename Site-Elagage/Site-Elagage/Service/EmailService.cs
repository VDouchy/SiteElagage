using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Site_Elagage.Interfaces;
using Site_Elagage.Model;

namespace Site_Elagage.Service
{
    public class EmailService : IEmailService
    {
        public async Task SendContactEmailAsync(ContactFormModel model)
        {
            MimeMessage email = new MimeMessage();
            email.From.Add(new MailboxAddress("Site Elagage", "ton-email@gmail.com"));
            email.To.Add(new MailboxAddress("Admin", "ton-email-reception@gmail.com"));
            email.Subject = model.Sujet;

            email.Body = new TextPart("plain")
            {
                Text = $"Message de {model.First_Name} {model.Last_Name} ({model.Email}) : \n\n {model.Message}"
            };

            using (SmtpClient smtp = new SmtpClient())
            {
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync("ton-email@gmail.com", "ton-code-secret");
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
        }
    }
}