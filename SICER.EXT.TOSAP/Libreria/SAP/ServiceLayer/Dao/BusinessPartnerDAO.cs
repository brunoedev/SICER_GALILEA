using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Exception;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Dao
{
    public class BusinessPartnerDAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public BusinessPartnerDAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse CreateBusinessPartner(BusinessPartners obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}BusinessPartners"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }

        public IRestResponse UpdateBusinessPartner(BusinessPartners obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}BusinessPartners('{obj.CardCode}')"
                , Method.PATCH
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }

        public IRestResponse GetBusinessPartner(string CardCode)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}BusinessPartners('{CardCode}')"
                , Method.GET
                , serviceLayerConnection.SessionId
                , null
                , null);
            return response;
        }

        public IRestResponse GetBusinessPartners(string sfilter)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}BusinessPartners{sfilter}"
                , Method.GET
              , serviceLayerConnection.SessionId
              , null
              );
            return response;
        }

        public static List<BusinessPartners> Search(ServiceLayerConnection slc, string sfilter, out string errorMessage)
        {
            errorMessage = string.Empty;
            List<BusinessPartners> result = new List<BusinessPartners>();
            var iResponse = new BusinessPartnerDAO(slc).GetBusinessPartners(sfilter);
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                errorMessage = ("[ServiceLayer.Exception] (BusinessPartners.Search) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);
            }
            else
            {
                JObject search = JObject.Parse(iResponse.Content);
                IList<JToken> results = search["value"].Children().ToList();
                foreach (var item in results)
                {
                    result.Add(item.ToObject<BusinessPartners>());
                }
            }

            return result;
        }

        public static bool GetById(ServiceLayerConnection slc, string cardCode, out BusinessPartners businessPartner, out string errorMessage)
        {
            errorMessage = string.Empty;
            businessPartner = null;
            var iResponse = new BusinessPartnerDAO(slc).GetBusinessPartner(cardCode);
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                errorMessage =
                    $"[ServiceLayer.Exception] (BusinessPartners.GetById) Message: {new ExceptionHandler(iResponse.Content).ErrorMessage}";
                return false;
            }

            businessPartner = new JavaScriptSerializer().Deserialize<BusinessPartners>(iResponse.Content);
            return true;
        }
    }
}
