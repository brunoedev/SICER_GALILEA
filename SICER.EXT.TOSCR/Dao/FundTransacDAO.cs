using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.OSL;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;


namespace SICER.EXT.TOSCR.Dao
{
    public static class FundTransacDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, oFundMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = oFunds.GetUriBaseAddress();
            t = oFunds.GetMethodTemplate(method, out requestMethod);
        }

        public static FundTransac RegistrerFundTransac(FundTransac fundTransac)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out js, out baseAddress, out t, oFundMethodEnum.RegistrerFundTransac, out requestMethod);
            candidate = new Uri(baseAddress.ToString() + "fund/transac");
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(fundTransac);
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

            return js.Deserialize<FundTransac>(tramaJson);

        }
    }
}
