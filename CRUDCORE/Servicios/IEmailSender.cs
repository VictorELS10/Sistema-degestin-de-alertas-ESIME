using System.Net.Mail;
using System.Net;

namespace CRUDCORE.Servicios
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string to, string subject, string body);

    }
}
