using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.Extensions;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;
using System.Collections.Generic;
using System.Net;
using System.Threading;

namespace SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao
{
    public class PurchaseInvoiceDAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public PurchaseInvoiceDAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse CreatePurchaseInvoice(PurchaseInvoices obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}PurchaseInvoices"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }

        public bool CreatePurchaseInvoice(ref PurchaseInvoices purchaseInvoice, out string errorMessage)
        {
            IRestResponse iResponse;
            int times = 2;
            bool bSuccess = false;
            errorMessage = string.Empty;
            while (times != 0)
            {
                try
                {
                    iResponse = CreatePurchaseInvoice(purchaseInvoice);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                    {
                        int iStatusCode = (int)iResponse.StatusCode;
                        errorMessage = $"[{iStatusCode}] {iStatusCode.GetEnumName(typeof(HttpStatusCode))}";
                        throw new System.Exception(new ExceptionHandler(iResponse.Content).ErrorMessage);
                    }

                    purchaseInvoice = JsonConvert.DeserializeObject<PurchaseInvoices>(iResponse.Content);
                    bSuccess = true;
                    break;
                }
                catch (System.Exception ex)
                {
                    bSuccess = false;
                    if (string.IsNullOrEmpty(ex.Message)) // There is not error message. Let's try again...
                    {
                        Thread.Sleep(2000); // Sleep for 2 seconds. Waiting for Service Layer to release, perhaps...
                        times--;
                        continue;
                    }

                    errorMessage = $"[ServiceLayer.Exception] (CreatePurchaseInvoice) :: { ex.Message }";                    
                    break;
                }
            }
            return bSuccess;
        }

        public bool CreatePurchaseInvoice(ref PurchaseInvoices purchaseInvoice, out string errorMessage, out string json)
        {
            json = JsonConvert.SerializeObject(purchaseInvoice
                  , Formatting.None
                  , new JsonSerializerSettings
                  {
                      NullValueHandling = NullValueHandling.Ignore
                  });

            return CreatePurchaseInvoice(ref purchaseInvoice, out errorMessage);
        }

        public IRestResponse CancelPurchaseInvoice(int iId)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}PurchaseInvoices({iId})/Cancel"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                );
            return response;
        }

        public IRestResponse GetPurchaseInvoices(string sfilter)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}PurchaseInvoices{sfilter}"
                , Method.GET
               , serviceLayerConnection.SessionId
               , null
               );
            return response;
        }

        public IRestResponse GetPurchaseInvoice(string id)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}PurchaseInvoices({id})"
                , Method.GET
               , serviceLayerConnection.SessionId
               , null
               );
            return response;
        }

        public IRestResponse UpdatePurchaseInvoice(PurchaseInvoices obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}PurchaseInvoices({obj.DocEntry})"
                , Method.PATCH
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }

        public bool UpdatePurchaseInvoice(ref PurchaseInvoices purchaseInvoice, out string errorMessage)
        {
            IRestResponse iResponse;
            int times = 2;
            bool bSuccess = false;
            errorMessage = string.Empty;
            while (times != 0)
            {
                try
                {
                    iResponse = UpdatePurchaseInvoice(purchaseInvoice);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.NoContent)
                    {
                        int iStatusCode = (int)iResponse.StatusCode;
                        errorMessage = $"[{iStatusCode}] {iStatusCode.GetEnumName(typeof(HttpStatusCode))}";
                        throw new System.Exception(new ExceptionHandler(iResponse.Content).ErrorMessage);
                    }

                    purchaseInvoice = JsonConvert.DeserializeObject<PurchaseInvoices>(iResponse.Content);
                    bSuccess = true;
                    break;
                }
                catch (System.Exception ex)
                {
                    bSuccess = false;
                    if (string.IsNullOrEmpty(ex.Message)) // There is not error message. Let's try again...
                    {
                        Thread.Sleep(2000); // Sleep for 2 seconds. Waiting for Service Layer to release, perhaps...
                        times--;
                        continue;
                    }

                    errorMessage = $"[ServiceLayer.Exception] (UpdatePurchaseInvoice) :: { ex.Message }";
                    break;
                }
            }
            return bSuccess;
        }

        public bool UpdatePurchaseInvoice(ref PurchaseInvoices purchaseInvoice, out string errorMessage, out string json)
        {
            json = JsonConvert.SerializeObject(purchaseInvoice
                  , Formatting.None
                  , new JsonSerializerSettings
                  {
                      NullValueHandling = NullValueHandling.Ignore
                  });

            return UpdatePurchaseInvoice(ref purchaseInvoice, out errorMessage);
        }

        /// <summary>
        /// Actualiza solo los campos indicados de la factura (PATCH parcial), sin reenviar el documento completo.
        /// </summary>
        public bool UpdatePurchaseInvoiceFields(int docEntry, Dictionary<string, object> fields, out string errorMessage)
        {
            IRestResponse iResponse;
            int times = 2;
            bool bSuccess = false;
            errorMessage = string.Empty;
            string json = JsonConvert.SerializeObject(fields, Formatting.None);
            while (times != 0)
            {
                try
                {
                    iResponse = MakeRequest(
                        $"{serviceLayerConnection.BaseUrl}PurchaseInvoices({docEntry})"
                        , Method.PATCH
                        , serviceLayerConnection.SessionId
                        , null
                        , null
                        , null
                        , json);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.NoContent)
                    {
                        int iStatusCode = (int)iResponse.StatusCode;
                        errorMessage = $"[{iStatusCode}] {iStatusCode.GetEnumName(typeof(HttpStatusCode))}";
                        throw new System.Exception(new ExceptionHandler(iResponse.Content).ErrorMessage);
                    }

                    bSuccess = true;
                    break;
                }
                catch (System.Exception ex)
                {
                    bSuccess = false;
                    if (string.IsNullOrEmpty(ex.Message)) // There is not error message. Let's try again...
                    {
                        Thread.Sleep(2000); // Sleep for 2 seconds. Waiting for Service Layer to release, perhaps...
                        times--;
                        continue;
                    }

                    errorMessage = $"[ServiceLayer.Exception] (UpdatePurchaseInvoiceFields) :: { ex.Message }";
                    break;
                }
            }
            return bSuccess;
        }

    }
}
