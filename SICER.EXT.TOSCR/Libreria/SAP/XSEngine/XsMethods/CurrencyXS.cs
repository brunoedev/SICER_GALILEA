using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using System.Configuration;
//using SICER.COMMON.UriColl.ASL;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods
{
    public class CurrencyXS : RestCall
    {
        public IRestResponse GetRate(string database, string isoCurr, string rateDate)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse response = MakeRequest(
                $"{uriBase}currency/getRate.xsjs?database={database}&isoCurr={isoCurr}&rateDate={rateDate}"
                , Method.GET
                , null
                , null
                , null);
            return response;
        }
    }
}
