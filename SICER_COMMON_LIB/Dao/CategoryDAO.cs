using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace SICER.COMMON.Dao
{
    public static class CategoryDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bCategoryMethodEnum method, out string requestMethod)
        {
            baseAddress = bCategory.GetUriBaseAddress();
            t = bCategory.GetMethodTemplate(method, out requestMethod);
        }

        public static Category GetCategoryById(int iId, bool bValidateNullResponse = false)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bCategoryMethodEnum.GetCategory, out requestMethod);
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

            var obj = JsonConvert.DeserializeObject<Category>(tramaJson);

            if (bValidateNullResponse && obj == null)
            {
                throw new Exception($"El objeto {nameof(Category)} con ID N° {iId} no ha sido identificado.");
            }

            return obj;
        }
    }
}
