using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Domains;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Exception;
//using SICER.COMMON.UriColl.ASL;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;


namespace SICER.EXT.TOSAP.Libreria.SAP.XSEngine.XsMethods
{
    public class IncomingPaymentXS : RestCall
    {
        public IncomingPayment GetIncomingPaymentByIdXS(string database, int docEntry)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse response = MakeRequest(
                    $"{uriBase}incomingPayments/getPayment.xsjs?database={database}&docEntry={docEntry}"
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
