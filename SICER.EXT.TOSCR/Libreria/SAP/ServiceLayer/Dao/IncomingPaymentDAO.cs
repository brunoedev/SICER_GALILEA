using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao
{
    public class IncomingPaymentDAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public IncomingPaymentDAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse CreateIncomingPayment(IncomingPayments obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}IncomingPayments"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);

            return response;
        }

        public IRestResponse UpdateIncomingPayment(IncomingPayments obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}IncomingPayments({obj.DocEntry})"
                , Method.PATCH
                , serviceLayerConnection.SessionId
                , null
                , obj);

            return response;
        }

        public IRestResponse CancelIncomingPayment(int iId)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}IncomingPayments({iId})/Cancel"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                );
            return response;
        }

        public IRestResponse GetIncomingPayments(string sfilter)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}IncomingPayments{sfilter}"
                , Method.GET
               , serviceLayerConnection.SessionId
               , null
               );
            return response;
        }

        public IRestResponse GetIncomingPayment(int DocEntry)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}IncomingPayments({DocEntry})"
                , Method.GET
                , serviceLayerConnection.SessionId
                , null
                , null);

            return response;
        }

        public static bool GetById(ServiceLayerConnection slc, int docEntry, out IncomingPayments incomingPayment, out string errorMessage)
        {
            errorMessage = string.Empty;
            incomingPayment = null;
            var iResponse = new IncomingPaymentDAO(slc).GetIncomingPayment(docEntry);
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                errorMessage =
                    $"[ServiceLayer.Exception] (IncomingPaymentDAO.GetById) Message: {new ExceptionHandler(iResponse.Content).ErrorMessage}";
                return false;
            }

            incomingPayment = new JavaScriptSerializer().Deserialize<IncomingPayments>(iResponse.Content);
            return true;
        }

        public static List<IncomingPayments> Search(ServiceLayerConnection slc, string sfilter, out string errorMessage)
        {
            errorMessage = string.Empty;
            List<IncomingPayments> result = new List<IncomingPayments>();
            var iResponse = new IncomingPaymentDAO(slc).GetIncomingPayments(sfilter);
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                errorMessage = ("[ServiceLayer.Exception] (IncomingPayments.Search) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);
            }
            else
            {
                JObject search = JObject.Parse(iResponse.Content);
                IList<JToken> results = search["value"].Children().ToList();
                foreach (var item in results)
                {
                    result.Add(item.ToObject<IncomingPayments>());
                }
            }

            return result;
        }
    }
}
