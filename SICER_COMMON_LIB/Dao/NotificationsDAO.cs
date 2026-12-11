using log4net;
using Newtonsoft.Json;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.Helpers;
using SICER.COMMON.Models;
using SICER.COMMON.UriColl.ASL;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace SICER.COMMON.Dao
{
    public class NotificationsDAO
    {
       

        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, aNotificationMethodEnum method, out string requestMethod)
        {

            baseAddress = aNotifications.GetUriBaseAddress();
            t = aNotifications.GetMethodTemplate(method, out requestMethod);
        }

        [Obsolete("Se recomienda utilizar el método SendMail() que recibe HttpClient como parámetro de entrada.", true)]
        public static void SendEmail(MailModel mailModel)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;

            GetUriTemp(out baseAddress, out t, aNotificationMethodEnum.SendMail, out requestMethod);
            string postData = new JavaScriptSerializer().Serialize(mailModel);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            candidate = new Uri($"{baseAddress}sendMail");
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }

        public static void SendEmail(MailModel mailModel, HttpClient client, ILog log = null)
        {
            var json = JsonConvert.SerializeObject(mailModel);
            var serviceUri = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            var url = $"{serviceUri}/api/Notification/SendMail";
            // Para enviar correo, no esperamos a la respuesta del servidor. En caso de error, se registra el log.
            new ApiHelper().PostAsync(url, json, client).ContinueWith(t => log?.Info(t.Exception), TaskContinuationOptions.OnlyOnFaulted); 
        }
    }
}
