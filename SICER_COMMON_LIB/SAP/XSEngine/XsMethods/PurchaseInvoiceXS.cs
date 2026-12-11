using Newtonsoft.Json;
using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.XSEngine.Domains;
using SICER.COMMON.SAP.XSEngine.Exception;
using SICER.COMMON.UriColl.ASL;
using System.Net;

namespace SICER.COMMON.SAP.XSEngine.XsMethods
{
    public class PurchaseInvoiceXS : RestCall
    {
        public int SearchPurchaseInvoice(string database, string cardCode, string folioPref, string folioNum)
        {
            int resultCount = 0;
            IRestResponse iResponse = MakeRequest(
                $"{aSAPXSEngine.GetUriBaseAddress()}purchaseInvoice/search.xsjs?database={database}&cardCode={cardCode}&folioPref={folioPref}&folioNum={folioNum}"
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
