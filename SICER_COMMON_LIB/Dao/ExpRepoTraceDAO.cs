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
    public static class ExpRepoTraceDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bExpRepoTraceMethodEnum method, out string requestMethod)
        {
            baseAddress = bExpRepoTrace.GetUriBaseAddress();
            t = bExpRepoTrace.GetMethodTemplate(method, out requestMethod);
        }

        public static List<ExpRepoTrace> GetExpRepoTraceByIdExpRepo(int iIdExpRepo)
        {
            List<ExpRepoTrace> bExpTracelist = null;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpRepoTraceMethodEnum.GetExpRepoTraces, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idExpReport", iIdExpRepo.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            bExpTracelist = JsonConvert.DeserializeObject<List<ExpRepoTrace>>(tramaJson);

            if (bExpTracelist == null) bExpTracelist = new List<ExpRepoTrace>();

            return bExpTracelist;
        }

        public static ExpRepoTrace CreateExpRepoTrace(ExpRepoTrace expRepoTrace)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bExpRepoTraceMethodEnum.CreateExpRepoTrace, out requestMethod);

            candidate = new Uri($"{baseAddress}expRepoTrace");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expRepoTrace);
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

            return JsonConvert.DeserializeObject<ExpRepoTrace>(tramaJson);
        }

        public static void DeleteExpReport(ExpRepoTrace expRepoTrace)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bExpRepoTraceMethodEnum.DeleteExpRepoTrace, out requestMethod);

            candidate = new Uri($"{baseAddress}expRepoTrace");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expRepoTrace);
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
