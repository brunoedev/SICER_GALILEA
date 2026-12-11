using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Dao
{
    public static class UserDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, bUserMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = bUsers.GetUriBaseAddress();
            t = bUsers.GetMethodTemplate(method, out requestMethod);
        }
        public static User GetUserById(int iId, bool bValidateNullResponse = false)
        {
            User user = null;
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out js, out baseAddress, out t, bUserMethodEnum.GetUser, out requestMethod);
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

            user = js.Deserialize<User>(tramaJson);
           
            return user;
        }
    }
}
