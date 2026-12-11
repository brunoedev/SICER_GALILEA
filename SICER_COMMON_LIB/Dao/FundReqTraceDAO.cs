
using Newtonsoft.Json;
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

namespace SICER.COMMON.Dao
{
    public static class FundReqTraceDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bFundReqTraceMethodEnum method, out string requestMethod)
        {
            baseAddress = bFundReqTrace.GetUriBaseAddress();
            t = bFundReqTrace.GetMethodTemplate(method, out requestMethod);
        }

        public static List<FundReqTrace> GetFundReqTraceByIdFundReq(int iIdFundReq)
        {
            List<FundReqTrace> bFundReqTracelist = null; ;

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bFundReqTraceMethodEnum.GetFundReqTraces, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idFundRequest", iIdFundReq.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            bFundReqTracelist = JsonConvert.DeserializeObject<List<FundReqTrace>>(tramaJson);

            if (bFundReqTracelist == null) bFundReqTracelist = new List<FundReqTrace>();

            return bFundReqTracelist;
        }

        public static FundReqTrace CreateFundReqTrace(FundReqTrace fundReqTrace)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bFundReqTraceMethodEnum.CreateFundReqTrace, out requestMethod);

            candidate = new Uri($"{baseAddress}FundReqTrace");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fundReqTrace);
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

            return JsonConvert.DeserializeObject<FundReqTrace>(tramaJson);
        }

        public static void DeleteFundReqTrace(FundReqTrace fundReqTrace)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bFundReqTraceMethodEnum.DeleteFundReqTrace, out requestMethod);

            candidate = new Uri($"{baseAddress}FundReqTrace");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fundReqTrace);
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

