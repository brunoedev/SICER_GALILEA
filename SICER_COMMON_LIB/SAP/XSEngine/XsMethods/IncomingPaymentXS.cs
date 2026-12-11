using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.XSEngine.Domains;
using SICER.COMMON.SAP.XSEngine.Exception;
using SICER.COMMON.UriColl.ASL;
using System.Collections.Generic;
using System.Linq;
using System.Net;


namespace SICER.COMMON.SAP.XSEngine.XsMethods
{
    public class IncomingPaymentXS : RestCall
    {
        public IncomingPayment GetIncomingPaymentByIdXS(string database, int docEntry)
        {
            IRestResponse response = MakeRequest(
                    $"{aSAPXSEngine.GetUriBaseAddress()}/incomingPayments/getPayment.xsjs?database={database}&docEntry={docEntry}"
                    , Method.GET
                    , null
                    , null
                    , null);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception(
                    $"[XSEngine.Exception] (GetIncomingPaymentByIdXS) Message: {new XsExceptionHandler(response.Content).ErrorMessage}. Operación cancelada.");
            }

            var jsonObj = JObject.Parse(response.Content);
            return JsonConvert.DeserializeObject<List<IncomingPayment>>(jsonObj["data"].ToString()).FirstOrDefault();
        }
    }

}
