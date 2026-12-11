using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.SharedModels;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Exception;
//using SICER.COMMON.UriColl.ASL;
using System.Collections.Generic;
using System.Configuration;
using System.Net;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods
{
    public class VendorPaymentXS : RestCall
    {
        public List<GetPaymentByDocumentIdData> GetPaymentByDocumentId(string database, int documentId, int invType, string docType)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse response = MakeRequest(
                $"{uriBase}vendorPayments/getPaymentByDocumentId.xsjs?database={database}&documentId={documentId}&invType={invType}&docType='{docType}'"
                , Method.GET
                , null
                , null
                , null);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception($"[XSEngine.Exception] (GetPaymentByDocumentId) Message: {new XsExceptionHandler(response.Content).ErrorMessage}. Operación cancelada.");
            }

            var jsonObj = JObject.Parse(response.Content);
            return JsonConvert.DeserializeObject<List<GetPaymentByDocumentIdData>>(jsonObj["data"].ToString());
        }
    }
}
