using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.SharedModels;
using SICER.COMMON.SAP.XSEngine.Exception;
using SICER.COMMON.UriColl.ASL;
using System.Collections.Generic;
using System.Net;

namespace SICER.COMMON.SAP.XSEngine.XsMethods
{
    public class InternalReconciliationsXS : RestCall
    {
        public List<GetSAPPendingInternalReconciliationsData> GetPendingInternalReconciliations(string database)
        {
            IRestResponse response = MakeRequest(
                $"{aSAPXSEngine.GetUriBaseAddress()}/internalReconciliations/getPending.xsjs?database={database}"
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
