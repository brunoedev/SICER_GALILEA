using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.ServiceLayer.Domains;


namespace SICER.COMMON.SAP.ServiceLayer.Dao
{
    public class SCR_OITR_DAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public SCR_OITR_DAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse AddRecord(_SCR_OITR obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}U_SCR_OITR"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }
    }
}
