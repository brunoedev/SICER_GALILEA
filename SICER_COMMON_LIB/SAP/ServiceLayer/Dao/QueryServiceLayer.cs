using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.ServiceLayer.Domains;
using SICER.COMMON.SAP.ServiceLayer.Exception;

namespace SICER.COMMON.SAP.ServiceLayer.Dao
{
    public class QueryServiceLayer : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public QueryServiceLayer(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public string QueryService_PostQuery(QueryServiceLayerBody body)
        {
            IRestResponse response = MakeRequest(
                urlRequest: $"{serviceLayerConnection.BaseUrl}/QueryService_PostQuery"
                , method: Method.POST
                , sessionID: serviceLayerConnection.SessionId
                , body: body);

            if (response.IsSuccessful)
            {
                return response.Content;
            }
            else
            {
                throw new System.Exception(new ExceptionHandler(response.Content).ErrorMessage);
            }
        }
    }
}
