using System.Net;
using System.Net.Mail;

namespace SICER.COMMON.Notifications.Mail
{
    public class MailClient : IMailSmtp
    {
        //public string From()
        //{
        //    return Properties.Resources.MailClientFrom;
        //}

        public SmtpClient MailSmptClient(string MailClientFrom, string MailClientPassw, string Host, int Port)
        {
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.UseDefaultCredentials = false;
            //smtpClient.Credentials = new NetworkCredential(Properties.Resources.MailClientFrom, Properties.Resources.MailClientPassw);
            //smtpClient.Port = 587;
            //smtpClient.Host = "smtp.office365.com";
            //smtpClient.Host = Properties.Resources.MailClientHost;/* "smtp.gmail.com";*/
            smtpClient.Credentials = new NetworkCredential(MailClientFrom, MailClientPassw);
            smtpClient.Port = Port;
            smtpClient.Host = Host;
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.EnableSsl = true;
            return smtpClient;
        }
    }
}
