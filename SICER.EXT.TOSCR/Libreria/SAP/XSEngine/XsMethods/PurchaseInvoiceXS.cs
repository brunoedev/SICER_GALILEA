using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Exception;
using System.Configuration;
//using SICER.COMMON.UriColl.ASL;
using System.Net;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods
{
    public class PurchaseInvoiceXS : RestCall
    {
        public int SearchPurchaseInvoice(string database, string cardCode, string folioPref, string folioNum)
        {
            int resultCount = 0;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse iResponse = MakeRequest(
                $"{uriBase}purchaseInvoice/search.xsjs?database={database}&cardCode={cardCode}&folioPref={folioPref}&folioNum={folioNum}"
                , Method.GET
                , null
                , null
                , null);

            if (iResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception(
                    $"[XSEngine.Exception](SearchPurchaseInvoice) Message: {new XsExceptionHandler(iResponse.Content).ErrorMessage}");
            }

            var searchResult = JsonConvert.DeserializeObject<SearchPurchaseInvoiceResult>(iResponse.Content);
            if (searchResult != null && searchResult.data != null)
            {
                resultCount = searchResult.size;
            }

            return resultCount;
        }
    }
}
