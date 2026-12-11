using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using System.Configuration;
//using SICER.COMMON.UriColl.ASL;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods
{
    public class PeriodCategoryXS : RestCall
    {
        public IRestResponse GetPeriodsCategory(string database, int periodCat)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse response = MakeRequest(
                $"{uriBase}periodsCategory/get.xsjs?database={database}&periodCat={periodCat}"
                , Method.GET
                , null
                , null
                , null);
            return response;
        }
    }
}
