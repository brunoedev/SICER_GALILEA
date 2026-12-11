using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Dao
{
    public static class FundReqDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, bFundReqMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = bFundReq.GetUriBaseAddress();
            t = bFundReq.GetMethodTemplate(method, out requestMethod);
        }

        internal static FundRequest GetFundRequestById(int iId)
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

            GetUriTemp(out js, out baseAddress, out t, bFundReqMethodEnum.GetFundRequest, out requestMethod);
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

            var fundReq = js.Deserialize<FundRequest>(tramaJson);
            
            return fundReq;
        }
    }
}
