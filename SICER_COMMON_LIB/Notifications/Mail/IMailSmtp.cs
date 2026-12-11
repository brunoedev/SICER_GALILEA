using System.Net.Mail;

namespace SICER.COMMON.Notifications.Mail
{
    public interface IMailSmtp
    {
        SmtpClient MailSmptClient(string MailClientFrom, string MailClientPassw, string Host, int Port);
        //string From();
    }
}
