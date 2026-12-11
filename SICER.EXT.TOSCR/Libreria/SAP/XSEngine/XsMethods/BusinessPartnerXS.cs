using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Exception;
using System.Configuration;
//using SICER.EXT.TOSCR.Libreria.UriColl.ASL;
using System.Net;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods
{
    public class BusinessPartnerXS : RestCall
    {
        public GetSAPBPartnerResult GetBusinessPartner(string database, string cType, string cardCode)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse iResponse = MakeRequest(
                $"{uriBase}businessPartner/get.xsjs?database={database}&type={cType}&code={cardCode}"
                , Method.GET
                , null
                , null
                , null);


            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                throw new System.Exception(
                    $"[XSEngine.Exception](GetBusinessPartner) Message: {new XsExceptionHandler(iResponse.Content).ErrorMessage}");
            }

            return JsonConvert.DeserializeObject<GetSAPBPartnerResult>(iResponse.Content);
        }
    }
}
