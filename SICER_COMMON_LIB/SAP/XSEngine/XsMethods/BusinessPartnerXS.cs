using Newtonsoft.Json;
using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.XSEngine.Domains;
using SICER.COMMON.SAP.XSEngine.Exception;
using SICER.COMMON.UriColl.ASL;
using System.Net;

namespace SICER.COMMON.SAP.XSEngine.XsMethods
{
    public class BusinessPartnerXS : RestCall
    {
        public GetSAPBPartnerResult GetBusinessPartner(string database, string cType, string cardCode)
        {
            IRestResponse iResponse = MakeRequest(
                $"{aSAPXSEngine.GetUriBaseAddress()}businessPartner/get.xsjs?database={database}&type={cType}&code={cardCode}"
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
