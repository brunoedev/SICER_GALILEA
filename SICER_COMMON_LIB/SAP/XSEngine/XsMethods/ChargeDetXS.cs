using Newtonsoft.Json;
using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.XSEngine.Domains;
using SICER.COMMON.SAP.XSEngine.Exception;
using SICER.COMMON.UriColl.ASL;
using System.Net;

namespace SICER.COMMON.SAP.XSEngine.XsMethods
{
    public class ChargeDetXS : RestCall
    {
        public ChargeDet GetChargeDet(string database, string cardCode, string encargo)
        {
            //SERVICIO XS-ENGINE PARA VALIDAR SI LA COMPAÑÍA SAP ES UNA EMPRESA AGENTE RETENEDOR
            IRestResponse iResponse = MakeRequest(
                 $"{aSAPXSEngine.GetUriBaseAddress()}/chargedet/get.xsjs?database={database}&code={cardCode}&encargo={encargo}"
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
