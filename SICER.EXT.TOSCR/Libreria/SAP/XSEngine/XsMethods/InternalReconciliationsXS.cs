using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.SharedModels;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Exception;
//using SICER.EXT.TOSCR.Libreria.UriColl.ASL;
using System.Collections.Generic;
using System.Configuration;
using System.Net;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods
{
    public class InternalReconciliationsXS : RestCall
    {
        public List<GetSAPPendingInternalReconciliationsData> GetPendingInternalReconciliations(string database)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse response = MakeRequest(
                $"{uriBase}internalReconciliations/getPending.xsjs?database={database}"
                , Method.GET
                , null
                , null
                , null);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception(
                    $"[XSEngine.Exception] (GetPendingInternalReconciliationsResult) Message: {new XsExceptionHandler(response.Content).ErrorMessage}. Operación cancelada.");
            }

            var jsonObj = JObject.Parse(response.Content);
            return JsonConvert.DeserializeObject<List<GetSAPPendingInternalReconciliationsData>>(jsonObj["data"].ToString());
        }
    }
}
