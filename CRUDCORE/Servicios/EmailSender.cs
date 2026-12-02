using System.Net;
using System.Net.Mail;
namespace CRUDCORE.Servicios

{
    
    public class EmailSender : IEmailSender

    {
        private readonly string _smtpHost = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _username = "usuario.alertas.zac@gmail.com";
        private readonly string _password = "seqz hsdv aqgx uxjq";
        private readonly string _fromEmail = "usuario.alertas.zac@gmail.com";

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            using (var smtpClient = new SmtpClient(_smtpHost, _smtpPort))
            {
                smtpClient.Credentials = new NetworkCredential(_username, _password);
                smtpClient.EnableSsl = true;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_fromEmail),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true

                };
                mailMessage.To.Add(to);

                await smtpClient.SendMailAsync(mailMessage);

            }
        }


    }
}
