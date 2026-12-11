using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.UriColl.ASL;

namespace SICER.COMMON.SAP.XSEngine.XsMethods
{
    public class ProjectXS : RestCall
    {
        public IRestResponse GetProjects(string database)
        {
            IRestResponse response = MakeRequest(
                $"{aSAPXSEngine.GetUriBaseAddress()}project/get.xsjs?database={database}"
                , Method.GET
                , null
                , null
                , null);
            return response;
        }
    }
}
