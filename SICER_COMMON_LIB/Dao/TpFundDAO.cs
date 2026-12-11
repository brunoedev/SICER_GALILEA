using Newtonsoft.Json;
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

namespace SICER.COMMON.Dao
{
    public static class TpFundDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bTpFundMethodEnum method, out string requestMethod)
        {

            baseAddress = bTpFunds.GetUriBaseAddress();
            t = bTpFunds.GetMethodTemplate(method, out requestMethod);
        }

        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, oFundMethodEnum method, out string requestMethod)
        {
            baseAddress = oFunds.GetUriBaseAddress();
            t = oFunds.GetMethodTemplate(method, out requestMethod);
        }

        public static TpFund GetTpFundById(int iId, bool bValidateNullResponse = false)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.GetTpFund, out requestMethod);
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

            var tpFund = JsonConvert.DeserializeObject<TpFund>(tramaJson);
            if (bValidateNullResponse && tpFund == null)
            {
                throw new Exception($"El objeto {nameof(TpFund)} con ID N° {iId} no ha sido identificado.");
            }

            return tpFund;
        }

        public static TpFund CreateTpFund(TpFund tpFund)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.CreateTpFund, out requestMethod);
            candidate = new Uri($"{baseAddress}TpFund");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tpFund);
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

            return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }

        public static TpFund UpdateTpFund(TpFund tpFund)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.UpdateTpFund, out requestMethod);
            candidate = new Uri($"{baseAddress}TpFund");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tpFund);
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

            return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }

        public static void DeleteTpFund(TpFund tpFund)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;

            GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.DeleteTpFund, out requestMethod);
            candidate = new Uri($"{baseAddress}TpFund");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tpFund);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.Headers.Set("Pragma", "no-cache");
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }

        public static List<TpFund> GetTpFunds(string idCompany = "", string idPolicy = "", string tpFundCode = "",
                                                     string tpFundName = "", string idBPartner = "", string orderCode = "")
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.GetTpFunds, out requestMethod);
            vals = new NameValueCollection();
            if (!string.IsNullOrEmpty(idCompany)) vals.Add("idCompany", idCompany);
            if (!string.IsNullOrEmpty(idPolicy)) vals.Add("idPolicy", idPolicy);
            if (!string.IsNullOrEmpty(tpFundCode)) vals.Add("tpFundCode", tpFundCode);
            if (!string.IsNullOrEmpty(tpFundName)) vals.Add("tpFundName", tpFundName);
            if (!string.IsNullOrEmpty(idBPartner)) vals.Add("idBPartner", idBPartner);
            if (!string.IsNullOrEmpty(orderCode)) vals.Add("orderCode", orderCode);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var tpFundList = JsonConvert.DeserializeObject<List<TpFund>>(tramaJson);

            return tpFundList;
        }

        public static TpFund CommitTpBalance(string id, string commitBalance, string currCode, string exchangeRate)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, oFundMethodEnum.CommitTpBalance, out requestMethod);
            vals = new NameValueCollection();
            if (!string.IsNullOrEmpty(id)) vals.Add("id", id);
            if (!string.IsNullOrEmpty(commitBalance)) vals.Add("commitBalance", commitBalance);
            if (!string.IsNullOrEmpty(currCode)) vals.Add("currCode", currCode);
            if (!string.IsNullOrEmpty(exchangeRate)) vals.Add("exchangeRate", exchangeRate);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(new TpFund());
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

            return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }
        public static TpFund UncommitTpBalance(string id, string commitBalance, string currCode, string exchangeRate)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, oFundMethodEnum.UncommitTpBalance, out requestMethod);
            vals = new NameValueCollection();
            if (!string.IsNullOrEmpty(id)) vals.Add("id", id);
            if (!string.IsNullOrEmpty(commitBalance)) vals.Add("commitBalance", commitBalance);
            if (!string.IsNullOrEmpty(currCode)) vals.Add("currCode", currCode);
            if (!string.IsNullOrEmpty(exchangeRate)) vals.Add("exchangeRate", exchangeRate);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(new TpFund());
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

            return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }
    }
}
