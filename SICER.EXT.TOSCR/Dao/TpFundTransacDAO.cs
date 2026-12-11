using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using SICER.COMMON.UriColl.OSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Dao
{
    public static class TpFundTransacDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, oFundMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = oFunds.GetUriBaseAddress();
            t = oFunds.GetMethodTemplate(method, out requestMethod);
        }

        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, bTpFundTransacMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = bTpFundTransac.GetUriBaseAddress();
            t = bTpFundTransac.GetMethodTemplate(method, out requestMethod);
        }

        public static TpFundTransac RegisterTpFundTransac(TpFundTransac tpFundTransac)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out js, out baseAddress, out t, oFundMethodEnum.RegistrerTpFundTransac, out requestMethod);
            candidate = new Uri(baseAddress.ToString() + "tpFund/transac");
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(tpFundTransac);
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

            return js.Deserialize<TpFundTransac>(tramaJson);

        }

        internal static List<TpFundTransac> GetTpFundTransacByIntegrationCode(string integrationCode)
        {
            List<TpFundTransac> tpFundTransacs;
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out js, out baseAddress, out t, bTpFundTransacMethodEnum.GetTpFundTransacs, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("integrationCode", integrationCode);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            tpFundTransacs = js.Deserialize<List<TpFundTransac>>(tramaJson);

            return tpFundTransacs;
        }

        public static List<TpFundTransac> TransferTpFund(List<TpFundTransac> tpFundTransacs)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out js, out baseAddress, out t, oFundMethodEnum.TransferTpFund, out requestMethod);
            //baseAddress = new Uri("http://localhost:54422/FundMService.svc/");
            candidate = new Uri(baseAddress.ToString() + "tpFund/transfer");            
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(tpFundTransacs);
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

            return js.Deserialize<List<TpFundTransac>>(tramaJson);

        }
    }
}
