using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Domains;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Exception;
using System.Configuration;
//using SICER.COMMON.UriColl.ASL;
using System.Net;

namespace SICER.EXT.TOSAP.Libreria.SAP.XSEngine.XsMethods
{
    public class ChargeDetXS : RestCall
    {
        public ChargeDet GetChargeDet(string database, string cardCode, string encargo)
        {
            //SERVICIO XS-ENGINE PARA VALIDAR SI LA COMPAÑÍA SAP ES UNA EMPRESA AGENTE RETENEDOR
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse iResponse = MakeRequest(
                 $"{uriBase}chargedet/get.xsjs?database={database}&code={cardCode}&encargo={encargo}"
                , Method.GET
                , null
                , null
                , null);

            if (iResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception(
                    $"[XSEngine.Exception](GetChargeDet) Message: {new XsExceptionHandler(iResponse.Content).ErrorMessage}");
            }

            return JsonConvert.DeserializeObject<ChargeDet>(iResponse.Content);
        }
    }
}
