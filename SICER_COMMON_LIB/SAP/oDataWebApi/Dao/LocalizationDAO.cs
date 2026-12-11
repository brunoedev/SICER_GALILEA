using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.oDataWebApi.Domains;
using SICER.COMMON.SAP.oDataWebApi.Exception;
using System.Collections.Generic;
using System.Net;

namespace SICER.COMMON.SAP.oDataWebApi.Dao
{
    public class LocalizationDAO
    {
        public List<Localization> GetLocalizationConfig(string companyDbName)
        {
            var _urlApi = UriColl.ASL.aODataSAPApi.GetUriBaseAddress().AbsoluteUri;
            IRestResponse restResponse = RestCall.MakeRequest($"{_urlApi}/oDataSb1M/{companyDbName}/Localization", Method.GET);
            if (restResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception($"[oDataWebApi.Exception] (GetLocalizationConfig) :: {new oDataExceptionHandler(restResponse.Content).ErrorMessage}");
            }

            var jsonObj = JObject.Parse(restResponse.Content);
            List<Localization> res = JsonConvert.DeserializeObject<List<Localization>>(jsonObj["value"].ToString());

            return res;
        }
    }
}
