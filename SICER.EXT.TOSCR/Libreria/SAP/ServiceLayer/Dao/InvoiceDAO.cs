using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;


namespace SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao
{
    public class InvoiceDAO : RestCall
    {
        private ServiceLayerConnection serviceLayerConnection;

        public InvoiceDAO(ServiceLayerConnection serviceLayerConnection)
        {
            this.serviceLayerConnection = serviceLayerConnection;
        }

        public IRestResponse CreateInvoice(Invoices obj)
        {
            IRestResponse response = MakeRequest(
                $"{serviceLayerConnection.BaseUrl}Invoices"
                , Method.POST
                , serviceLayerConnection.SessionId
                , null
                , obj);
            return response;
        }
    }
}
