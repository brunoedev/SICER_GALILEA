using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace SICER.COMMON.Dao
{
    public static class SeriesDocTypeDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bSeriesDocTypeMethodEnum method, out string requestMethod)
        {

            baseAddress = bSeriesDocType.GetUriBaseAddress();
            t = bSeriesDocType.GetMethodTemplate(method, out requestMethod);
        }

        public static List<SeriesDocType> GetSeriesDocTypes(int? id, int? idPolicy, int? docSubType, string docType = "")
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bSeriesDocTypeMethodEnum.GetSeriesDocType, out requestMethod);
            vals = new NameValueCollection();
            if (id.HasValue) vals.Add("id", id.ToString());
            if (idPolicy.HasValue) vals.Add("idPolicy", idPolicy.ToString());
            if (!string.IsNullOrEmpty(docType)) vals.Add("docType", docType);
            if (docSubType.HasValue) vals.Add("docSubType", docSubType.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var result = JsonConvert.DeserializeObject<List<SeriesDocType>>(tramaJson);
            if (result == null) result = new List<SeriesDocType>();

            return result;
        }
    }
}
