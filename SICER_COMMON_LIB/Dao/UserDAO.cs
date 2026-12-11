using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.COMMON.Dao
{
    public static class UserDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bUserMethodEnum method, out string requestMethod)
        {

            baseAddress = bUsers.GetUriBaseAddress();
            t = bUsers.GetMethodTemplate(method, out requestMethod);
        }

        public static User GetUserById(int iId, bool bValidateNullResponse = false)
        {
            //
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bUserMethodEnum.GetUser, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", iId.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var user = JsonConvert.DeserializeObject<User>(tramaJson);

            if (bValidateNullResponse && user == null)
            {
                throw new Exception($"El objeto {nameof(User)} con ID N° {iId} no ha sido identificado.");
            }

            return user;
        }

        public static User UpdateUser(User fund)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bUserMethodEnum.UpdateUser, out requestMethod);

            candidate = new Uri($"{baseAddress}User");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fund);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            request.GetRequestStream().Write(data, 0, data.Length);

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<User>(tramaJson);
        }
    }
}
