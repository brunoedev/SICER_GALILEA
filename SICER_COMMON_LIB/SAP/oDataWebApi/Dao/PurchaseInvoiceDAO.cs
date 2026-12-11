using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.oDataWebApi.Domains;
using SICER.COMMON.SAP.oDataWebApi.Exception;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace SICER.COMMON.SAP.oDataWebApi.Dao
{
    public class PurchaseInvoiceDAO
    {
        public int SearchPurchaseInvoice(string companyDbName, string cardCode, string folioPref, string folioNum)
        {
            int resultCount = 0;
            var _urlApi = UriColl.ASL.aODataSAPApi.GetUriBaseAddress().AbsoluteUri;

            string query = "";
            if (!string.IsNullOrEmpty(cardCode))
            {
                query += $"and (CardCode eq '{cardCode}')";
            }
            if (!string.IsNullOrEmpty(folioPref))
            {
                query += $"and (FolioPref eq '{folioPref}')";
            }
            if (!string.IsNullOrEmpty(folioNum))
            {
                query += $"and (FolioNum eq '{folioNum}')";
            }
            var restResponse = RestCall.MakeRequest($"{_urlApi}/oDataSb1M/{companyDbName}/PurchaseInvoices?$select=DocEntry&filter=(1 eq 1){query}", Method.GET);
            if (restResponse.StatusCode == HttpStatusCode.OK)
            {
                var jsonObj = JObject.Parse(restResponse.Content);
                var resp = JsonConvert.DeserializeObject<List<SearchPurchaseInvoiceResult>>(jsonObj["value"].ToString());
                resultCount = resp.Count();
            }
            else
            {
                throw new System.Exception($"[oDataWebApi.Exception](SearchPurchaseInvoice) :: {new oDataExceptionHandler(restResponse.Content).ErrorMessage}");
            }

            return resultCount;
        }
    }
}
