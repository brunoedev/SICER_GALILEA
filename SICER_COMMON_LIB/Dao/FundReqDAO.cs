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
    public static class FundReqDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bFundReqMethodEnum method, out string requestMethod)
        {
            baseAddress = bFundReq.GetUriBaseAddress();
            t = bFundReq.GetMethodTemplate(method, out requestMethod);
        }

        public static FundRequest GetFundRequestById(int iId, bool bValidateNullResponse = false)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bFundReqMethodEnum.GetFundRequest, out requestMethod);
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

            var obj = JsonConvert.DeserializeObject<FundRequest>(tramaJson);

            if (bValidateNullResponse && obj == null)
            {
                throw new Exception($"El objeto {nameof(FundRequest)} con ID N° {iId} no ha sido identificado.");
            }

            return obj;
        }

        public static FundRequest CreateFundRequest(FundRequest fundReq)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bFundReqMethodEnum.CreateFundReq, out requestMethod);

            candidate = new Uri($"{baseAddress}fundRequest");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fundReq);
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

            return JsonConvert.DeserializeObject<FundRequest>(tramaJson);
        }

        public static FundRequest UpdateFundRequest(FundRequest fundReq)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bFundReqMethodEnum.UpdateFundReq, out requestMethod);

            candidate = new Uri($"{baseAddress}fundRequest");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fundReq);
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

            return JsonConvert.DeserializeObject<FundRequest>(tramaJson);
        }

        public static void DeleteFundRequest(FundRequest fundReq)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bFundReqMethodEnum.DeleteFundReq, out requestMethod);

            candidate = new Uri($"{baseAddress}fundRequest");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fundReq);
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
