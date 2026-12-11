using RestSharp;
using SICER.EXT.TOSCR.Libreria.SAP.Commons;
using System.Configuration;
//using SICER.EXT.TOSCR.Libreria.UriColl.ASL;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods
{
    public class ProjectXS : RestCall
    {
        public IRestResponse GetProjects(string database)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse response = MakeRequest(
                $"{uriBase}project/get.xsjs?database={database}"
                , Method.GET
                , null
                , null
                , null);
            return response;
        }
    }
}
