using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.Extensions;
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
    public static class FundDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, bFundMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = bFunds.GetUriBaseAddress();
            t = bFunds.GetMethodTemplate(method, out requestMethod);
        }

        internal static Fund GetFundById(int iId)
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

            GetUriTemp(out js, out baseAddress, out t, bFundMethodEnum.GetFund, out requestMethod);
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

            var fund = js.Deserialize<Fund>(tramaJson);

            return fund;
        }

        internal static List<Fund> GetFundByCode(string fundCode)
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

            GetUriTemp(out js, out baseAddress, out t, bFundMethodEnum.GetFunds, out requestMethod);
            //baseAddress = new Uri("");
            vals = new NameValueCollection();
            vals.Add("fundCode", fundCode);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var funds = js.Deserialize<List<Fund>>(tramaJson);

            return funds;
        }

        internal static Fund CreateFund(Fund fund)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out js, out baseAddress, out t, bFundMethodEnum.CreateFund, out requestMethod);

            candidate = new Uri(baseAddress.ToString() + "fund");
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(fund);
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

            return js.Deserialize<Fund>(tramaJson);
        }

        internal static Fund UpdateFund(Fund fund)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out js, out baseAddress, out t, bFundMethodEnum.UpdateFund, out requestMethod);

            candidate = new Uri(baseAddress.ToString() + "fund");
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(fund);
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

            return js.Deserialize<Fund>(tramaJson);
        }

        internal static void DeleteFund(Fund fund)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            NameValueCollection vals;
            GetUriTemp(out js, out baseAddress, out t, bFundMethodEnum.DeleteFund, out requestMethod);

            //vals = new NameValueCollection();
            //vals.Add("id", idFund.ToString());

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.GetResponse();


            candidate = new Uri(baseAddress.ToString() + "Fund");
            tm = t.Match(baseAddress, candidate);

            string postData = js.Serialize(fund);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.Headers.Set("Pragma", "no-cache");
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }
    }
}
