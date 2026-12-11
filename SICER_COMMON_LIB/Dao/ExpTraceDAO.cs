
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
    public static class ExpTraceDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bExpTraceMethodEnum method, out string requestMethod)
        {
            baseAddress = bExpTrace.GetUriBaseAddress();
            t = bExpTrace.GetMethodTemplate(method, out requestMethod);
        }

        public static List<ExpTrace> GetExpTraceByIdExp(int iIdExp)
        {
            List<ExpTrace> bExpTracelist = null;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpTraceMethodEnum.GetExpTraces, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idExpense", iIdExp.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            bExpTracelist = JsonConvert.DeserializeObject<List<ExpTrace>>(tramaJson);

            if (bExpTracelist == null) bExpTracelist = new List<ExpTrace>();

            return bExpTracelist;
        }

        public static ExpTrace CreateExpTrace(ExpTrace expTrace)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bExpTraceMethodEnum.CreateExpTrace, out requestMethod);

            candidate = new Uri($"{baseAddress}expTrace");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expTrace);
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

            return JsonConvert.DeserializeObject<ExpTrace>(tramaJson);
        }
    }
}
