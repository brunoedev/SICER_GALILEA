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
    public class TaxDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bTaxMethodEnum method, out string requestMethod)
        {
            baseAddress = bTax.GetUriBaseAddress();
            t = bTax.GetMethodTemplate(method, out requestMethod);
        }

        public static List<Tax> GetTaxes(int? id = null, int? idPolicy = null, string taxcode = "", string taxname = "")
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bTaxMethodEnum.GetTaxes, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", id.ToString());
            vals.Add("idPolicy", idPolicy.ToString());
            vals.Add("taxcode", taxcode.ToString());
            vals.Add("taxname", taxname.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<List<Tax>>(tramaJson);
        }
    }
}
