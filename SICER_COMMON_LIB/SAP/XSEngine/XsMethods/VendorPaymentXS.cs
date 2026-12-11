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
    public class VendorPaymentXS : RestCall
    {
        public List<GetPaymentByDocumentIdData> GetPaymentByDocumentId(string database, int documentId, int invType, string docType)
        {
            IRestResponse response = MakeRequest(
                $"{aSAPXSEngine.GetUriBaseAddress()}vendorPayments/getPaymentByDocumentId.xsjs?database={database}&documentId={documentId}&invType={invType}&docType='{docType}'"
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
