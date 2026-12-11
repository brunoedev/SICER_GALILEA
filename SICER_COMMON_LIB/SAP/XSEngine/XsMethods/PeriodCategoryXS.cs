using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.UriColl.ASL;

namespace SICER.COMMON.SAP.XSEngine.XsMethods
{
    public class PeriodCategoryXS : RestCall
    {
        public IRestResponse GetPeriodsCategory(string database, int periodCat)
        {
            IRestResponse response = MakeRequest(
                $"{aSAPXSEngine.GetUriBaseAddress()}periodsCategory/get.xsjs?database={database}&periodCat={periodCat}"
                , Method.GET
                , null
                , null
                , null);
            return response;
        }
    }
}
