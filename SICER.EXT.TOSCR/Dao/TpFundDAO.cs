using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Dao
{
    public static class TpFundDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, bTpFundMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = bTpFunds.GetUriBaseAddress();
            t = bTpFunds.GetMethodTemplate(method, out requestMethod);
        }

        internal static TpFund GetTpFundById(int iId)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out js, out baseAddress, out t, bTpFundMethodEnum.GetTpFund, out requestMethod);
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

            var tpFund = js.Deserialize<TpFund>(tramaJson);
                      
            return tpFund;
        }

        internal static TpFund CreateTpFund(TpFund tpFund)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out js, out baseAddress, out t, bTpFundMethodEnum.CreateTpFund, out requestMethod);
            candidate = new Uri(baseAddress.ToString() + "TpFund");
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(tpFund);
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

            return js.Deserialize<TpFund>(tramaJson);
        }

        internal static TpFund UpdateTpFund(TpFund tpFund)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out js, out baseAddress, out t, bTpFundMethodEnum.UpdateTpFund, out requestMethod);
            candidate = new Uri(baseAddress.ToString() + "TpFund");
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(tpFund);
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

            return js.Deserialize<TpFund>(tramaJson);
        }

        internal static void DeleteTpFund(TpFund tpFund)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;

            GetUriTemp(out js, out baseAddress, out t, bTpFundMethodEnum.DeleteTpFund, out requestMethod);
            candidate = new Uri(baseAddress.ToString() + "TpFund");
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(tpFund);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.Headers.Set("Pragma", "no-cache");
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }

        internal static List<TpFund> GetTpFundByCode(string tpFundCode)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out js, out baseAddress, out t, bTpFundMethodEnum.GetTpFunds, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("tpFundCode", tpFundCode.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var tpFundList = js.Deserialize<List<TpFund>>(tramaJson);

            return tpFundList;
        }
    }
}
