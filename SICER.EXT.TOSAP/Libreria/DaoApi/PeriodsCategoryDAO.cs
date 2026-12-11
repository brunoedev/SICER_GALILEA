using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSAP.Herramientas;
using SICER.EXT.TOSAP.Libreria.ModelViewApi;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;

namespace SICER.EXT.TOSAP.Libreria.DaoApi
{
    public class PeriodsCategoryDAO
    {
        public static List<MPeriodsCategory> get(string database)
        {
            string url = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData");

            var res = new List<MPeriodsCategory>();
            try
            {
                var query = $"?$select=GLGainXdif,GLLossXdif&$filter=Year eq {DateTime.Today.Year}";

                var restResponse = RestCall.makeRequest($"{url}/oDataSb1M/{database}/PeriodsCategory{query}", Method.GET);
                if (restResponse.StatusCode == HttpStatusCode.OK)
                {
                    var jsonObj = JObject.Parse(restResponse.Content);
                    res = JsonConvert.DeserializeObject<List<MPeriodsCategory>>(jsonObj["value"].ToString());
                }
            }
            catch (System.Exception) { }


            return res;
        }
    }
}
