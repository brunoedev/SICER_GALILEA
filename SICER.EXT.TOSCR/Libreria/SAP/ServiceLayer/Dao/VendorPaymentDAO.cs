using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.Extensions;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;
using System.Net;
using System.Threading;

namespace SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao
{
    public class VendorPaymentDAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public VendorPaymentDAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse CreateVendorPayment(VendorPayments obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}VendorPayments"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);

            return response;
        }

        public bool CreateVendorPayment(ref VendorPayments vendorPayment, out string errorMessage)
        {
            IRestResponse iResponse;
            int times = 2;
            bool bSuccess = false;
            errorMessage = string.Empty;
            while (times != 0)
            {
                try
                {
                    iResponse = CreateVendorPayment(vendorPayment);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                    {
                        int iStatusCode = (int)iResponse.StatusCode;
                        errorMessage = $"[{iStatusCode}] {iStatusCode.GetEnumName(typeof(HttpStatusCode))}";
                        throw new System.Exception(new ExceptionHandler(iResponse.Content).ErrorMessage);
                    }

                    vendorPayment = JsonConvert.DeserializeObject<VendorPayments>(iResponse.Content);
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

                    errorMessage = $"[ServiceLayer.Exception] (CreateVendorPayment) :: { ex.Message }";
                    break;
                }
            }
            return bSuccess;
        }

        public bool CreateVendorPayment(ref VendorPayments vendorPayment, out string errorMessage, out string json)
        {
            json = JsonConvert.SerializeObject(vendorPayment
                  , Formatting.None
                  , new JsonSerializerSettings
                  {
                      NullValueHandling = NullValueHandling.Ignore
                  });

            return CreateVendorPayment(ref vendorPayment, out errorMessage);
        }

        public IRestResponse CancelVendorPayment(int iId)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}VendorPayments({iId})/Cancel"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                );
            return response;
        }

    }
}
