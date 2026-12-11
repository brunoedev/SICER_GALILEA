using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.Models;
using SICER.COMMON.UriColl.ASL;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Dao
{
    public static class NotificationsDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, aNotificationMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = aNotifications.GetUriBaseAddress();
            t = aNotifications.GetMethodTemplate(method, out requestMethod);
        }

        public static void SendEmail(MailModel mailModel)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;

            GetUriTemp(out js, out baseAddress, out t, aNotificationMethodEnum.SendMail, out requestMethod);
            string postData = js.Serialize(mailModel);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            candidate = new Uri(baseAddress.ToString() + "sendMail");
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }
    }
}
