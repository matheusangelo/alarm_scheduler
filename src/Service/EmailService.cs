using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace AlarmService
{
    public class EmailSender
    {
        public void Send(string to, string subject, string body)
        {
            var smtp = new SmtpClient(
                ConfigurationManager.AppSettings["SmtpHost"],
                int.Parse(ConfigurationManager.AppSettings["SmtpPort"])
            );

            smtp.Credentials = new NetworkCredential(
                ConfigurationManager.AppSettings["SmtpUser"],
                ConfigurationManager.AppSettings["SmtpPassword"]
            );

            smtp.EnableSsl = true;

            var mail = new MailMessage(
                ConfigurationManager.AppSettings["SmtpUser"],
                to,
                subject,
                body
            );

            smtp.Send(mail);
        }
    }
}
