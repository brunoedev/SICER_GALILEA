using log4net;
using Newtonsoft.Json;
using SICER.EXT.TOSCR.Libreria.DTOs;
using SICER.EXT.TOSCR.Libreria.Enums.UriColl;
using SICER.EXT.TOSCR.Libreria.Helpers;
using SICER.EXT.TOSCR.Libreria.Models;

using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Dao
{
    public class NotificationsDAO
    {
       

        [Obsolete("Se recomienda utilizar el método SendMail() que recibe HttpClient como parámetro de entrada.", true)]
        public static void SendEmail(MailModel mailModel)
        {
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;

            //GetUriTemp(out baseAddress, out t, aNotificationMethodEnum.SendMail, out requestMethod);
            //string postData = new JavaScriptSerializer().Serialize(mailModel);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //candidate = new Uri($"{baseAddress}sendMail");
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, MailModel>()
                                        .ResponseDataPost($"{uriBase}/api/Notification/SendMail", mailModel);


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
