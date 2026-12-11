using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.Extensions;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains.JournalEntriesList;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;
using System.Linq;
using System.Net;
using System.Threading;

namespace SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao
{
    public class JournalEntryDAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public JournalEntryDAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse CreateJournalEntry(JournalEntries obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}JournalEntries"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }

        public bool CreateJournalEntry(ref JournalEntries journalEntry, out string errorMessage)
        {
            IRestResponse iResponse;
            int times = 2;
            bool bSuccess = false;
            errorMessage = string.Empty;
            while (times != 0)
            {
                try
                {
                    iResponse = CreateJournalEntry(journalEntry);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                    {
                        int iStatusCode = (int)iResponse.StatusCode;
                        errorMessage = $"[{iStatusCode}] {iStatusCode.GetEnumName(typeof(HttpStatusCode))}";
                        throw new System.Exception(new ExceptionHandler(iResponse.Content).ErrorMessage);
                    }

                    journalEntry = JsonConvert.DeserializeObject<JournalEntries>(iResponse.Content);
                    bSuccess = true;
                    break;
                }
                catch (System.Exception ex)
                {
                    bSuccess = false;
                    if (string.IsNullOrEmpty(ex.Message)) // There is not message. Let's try again...
                    {
                        Thread.Sleep(2000); // Sleep for 2 seconds. Waiting for Service Layer to release, perhaps...
                        times--;
                        continue;
                    }

                    errorMessage = $"[ServiceLayer.Exception] (CreateJournalEntry) :: { ex.Message }";
                    break;
                }
            }
            return bSuccess;
        }

        public bool CreateJournalEntry(ref JournalEntries journalEntry, out string errorMessage, out string json)
        {

            json = JsonConvert.SerializeObject(journalEntry
                  , Formatting.None
                  , new JsonSerializerSettings
                  {
                      NullValueHandling = NullValueHandling.Ignore
                  });

            return CreateJournalEntry(ref journalEntry, out errorMessage);
        }

        public IRestResponse UpdateJournalEntry(JournalEntries obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}JournalEntries({obj.JdtNum})"
                , Method.PATCH
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }

        public IRestResponse CancelJournalEntry(int iId)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}JournalEntries({iId})/Cancel"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                );
            return response;
        }

        public IRestResponse GetJournalEntryVendorPayment(int IdVendorPayment)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}JournalEntries?$select=JdtNum&$filter=Original eq {IdVendorPayment} and OriginalJournal eq 'ttVendorPayment'"
                , Method.GET
               , serviceLayerConnection.SessionId
               , null
               );
            return response;
        }

        public JournalEntries GetJournalEntryIncomingPayment(int IdIncomingPayment, string columns = "")
        {
            IRestResponse iResponse = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}JournalEntries?{(!string.IsNullOrEmpty(columns) ? $"$select={columns}&" : "")}$filter=Original eq {IdIncomingPayment} and OriginalJournal eq 'ttReceipt'"
                , Method.GET
               , serviceLayerConnection.SessionId
               , null
               );

            if (iResponse.StatusCode != HttpStatusCode.Created && iResponse.StatusCode != HttpStatusCode.OK)
            {
                var errorMessage = $"[ServiceLayer.Exception] (GetJournalEntryIncomingPayment) {new ExceptionHandler(iResponse.Content).ErrorMessage}. Operación cancelada.";
                throw new System.Exception(errorMessage);
            }

            var result = JsonConvert.DeserializeObject<JournalEntriesList>(iResponse.Content);
            return result.value.FirstOrDefault();
        }

        public IRestResponse GetJournalEntries(string sfilter)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}JournalEntries{sfilter}"
                , Method.GET
               , serviceLayerConnection.SessionId
               , null
               );
            return response;
        }
    }
}
