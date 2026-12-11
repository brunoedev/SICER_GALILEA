using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Exception;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Dao
{
    public class CreditNoteDAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public CreditNoteDAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse CreateCreditNote(CreditNotes obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}CreditNotes"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }

        public IRestResponse CancelCreditNote(int iId)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}CreditNotes({iId})/Cancel"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                );
            return response;
        }

        public IRestResponse GetCreditNotes(string sfilter)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}CreditNotes{sfilter}"
                , Method.GET
               , serviceLayerConnection.SessionId
               , null
               );
            return response;
        }

        public IRestResponse GetCreditNote(string id)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}CreditNotes({id})"
                , Method.GET
               , serviceLayerConnection.SessionId
               , null
               );
            return response;
        }

        public IRestResponse UpdateCreditNote(CreditNotes obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}CreditNotes({obj.DocEntry})"
                , Method.PATCH
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }

        public static List<CreditNotes> Search(ServiceLayerConnection slc, string sfilter, out string errorMessage)
        {
            errorMessage = string.Empty;
            List<CreditNotes> result = new List<CreditNotes>();
            var iResponse = new BusinessPartnerDAO(slc).GetBusinessPartners(sfilter);
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                errorMessage = ("[ServiceLayer.Exception] (CreditNotes.Search) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);
            }
            else
            {
                JObject search = JObject.Parse(iResponse.Content);
                IList<JToken> results = search["value"].Children().ToList();
                foreach (var item in results)
                {
                    result.Add(item.ToObject<CreditNotes>());
                }
            }

            return result;
        }
    }
}
