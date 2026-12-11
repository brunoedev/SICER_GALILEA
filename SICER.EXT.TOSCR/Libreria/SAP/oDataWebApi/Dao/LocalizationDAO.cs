using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.oDataWebApi.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.oDataWebApi.Exception;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;

namespace SICER.EXT.TOSCR.Libreria.SAP.oDataWebApi.Dao
{
    public class LocalizationDAO
    {
        public List<Localization> GetLocalizationConfig(string companyDbName)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData");


            var _urlApi = new Uri(uriBase).AbsoluteUri;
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
