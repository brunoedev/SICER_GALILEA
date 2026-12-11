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
    public static class TpFundTransacDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, oFundMethodEnum method, out string requestMethod)
        {

            baseAddress = oFunds.GetUriBaseAddress();
            t = oFunds.GetMethodTemplate(method, out requestMethod);
        }

        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bTpFundTransacMethodEnum method, out string requestMethod)
        {

            baseAddress = bTpFundTransac.GetUriBaseAddress();
            t = bTpFundTransac.GetMethodTemplate(method, out requestMethod);
        }

        public static TpFundTransac RegisterTpFundTransac(TpFundTransac tpFundTransac)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            //NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, oFundMethodEnum.RegistrerTpFundTransac, out requestMethod);
            candidate = new Uri($"{baseAddress}tpFund/transac");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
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

            return JsonConvert.DeserializeObject<TpFundTransac>(tramaJson);

        }

        public static List<TpFundTransac> GetTpFundTransactions(string idCompany = "", string idTpFund = "", string operationCode = "", string integrationCode = "")
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.GetTpFundTransacs, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany);
            vals.Add("idTpFund", idTpFund);
            vals.Add("operationCode", operationCode);
            vals.Add("integrationCode", integrationCode);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<List<TpFundTransac>>(tramaJson);
        }

        public static TpFundTransac UpdateTpFundTransac(TpFundTransac tpFundTransac)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.UpdateTpFundTransac, out requestMethod);
            candidate = new Uri($"{baseAddress}TpFundTransac");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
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

            return JsonConvert.DeserializeObject<TpFundTransac>(tramaJson);

        }

        public static void DeleteFundTransac(TpFundTransac tpFundTransac)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.DeleteTpFundTransac, out requestMethod);

            candidate = new Uri($"{baseAddress}TpFundTransac");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.Headers.Set("Pragma", "no-cache");
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }



        public static List<TpFundTransac> GetPendentsTpFundTransactions(int iIdCompany)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.GetPendentsTpFundTransactions, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", iIdCompany.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<List<TpFundTransac>>(tramaJson);
        }

        public static TpFundTransac CreateTpFundTransac(TpFundTransac tpFundTransac)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.CreateTpFundTransac, out requestMethod);
            candidate = new Uri($"{baseAddress}TpFundTransac");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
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

            return JsonConvert.DeserializeObject<TpFundTransac>(tramaJson);

        }

        public static TpFundTransac UpdateTpFundTransDet(TpFundTransDet tDet)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.UpdateTpFundTransDet, out requestMethod);
            candidate = new Uri($"{baseAddress}TpFundTransDet");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tDet);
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

            return JsonConvert.DeserializeObject<TpFundTransac>(tramaJson);

        }

        public static TpFundTransDet CreateTpFundTransDet(TpFundTransDet tDet)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.CreateTpFundTransDet, out requestMethod);
            candidate = new Uri($"{baseAddress}TpFundTransDet");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tDet);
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

            return JsonConvert.DeserializeObject<TpFundTransDet>(tramaJson);

        }

        public static void DeleteTpFundTransDet(TpFundTransDet tDet)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.DeleteTpFundTransDet, out requestMethod);

            candidate = new Uri($"{baseAddress}TpFundTransDet");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(tDet);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.Headers.Set("Pragma", "no-cache");
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }

        public static List<TpFundTransac> TransferTpFund(List<TpFundTransac> tpFundTransacs)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;

            GetUriTemp(out baseAddress, out t, oFundMethodEnum.TransferTpFund, out requestMethod);
            candidate = new Uri($"{baseAddress}tpFund/transfer");
            tm = t.Match(baseAddress, candidate);

            var js = new JavaScriptSerializer();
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

            return JsonConvert.DeserializeObject<List<TpFundTransac>>(tramaJson);

        }
    }
}
