using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.UriColl.ASL;

namespace SICER.COMMON.SAP.XSEngine.XsMethods
{
    public class CurrencyXS : RestCall
    {
        public IRestResponse GetRate(string database, string isoCurr, string rateDate)
        {
            IRestResponse response = MakeRequest(
                $"{aSAPXSEngine.GetUriBaseAddress()}currency/getRate.xsjs?database={database}&isoCurr={isoCurr}&rateDate={rateDate}"
                , Method.GET
                , null
                , null
                , null);
            return response;
        }
    }
}
