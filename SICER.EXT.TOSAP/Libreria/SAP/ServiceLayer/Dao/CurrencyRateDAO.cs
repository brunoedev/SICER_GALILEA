using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Dao
{
    public class CurrencyRateDAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public CurrencyRateDAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse GetCurrencyRate(CurrencyRate obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}SBOBobService_GetCurrencyRate"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }
    }
}
