using Newtonsoft.Json;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.UriColl;

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Net;

namespace SICER.EXT.TOSCR.Libreria.Dao
{
    public class TaxDAO
    {

        public static List<Tax> GetTaxes(int? id = null, int? idPolicy = null, string taxcode = "", string taxname = "")
        {

            var res = new List<Tax>();
            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

                var restResponse = new Helpers.HttpClientApiResult<Tax, object>()
                   .ResponseDataGet($"{uriBase}/api/Tax/Search2?Id={id}&IdPolicy={idPolicy}&TaxCode={taxcode}&TaxName={taxname}");

                if (restResponse?.IsValid ?? false)
                {
                    res.AddRange(restResponse.EntityList);
                }
            }
            catch (System.Exception ex) { }

            return res ?? new List<Tax>(); ;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bTaxMethodEnum.GetTaxes, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("id", id.ToString());
            //vals.Add("idPolicy", idPolicy.ToString());
            //vals.Add("taxcode", taxcode.ToString());
            //vals.Add("taxname", taxname.ToString());

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<List<Tax>>(tramaJson);
        }
    }
}
