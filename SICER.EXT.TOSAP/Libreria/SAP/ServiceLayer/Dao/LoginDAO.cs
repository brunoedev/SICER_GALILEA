using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains;
using System;
using System.Configuration;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Dao
{
    public class LoginDAO : RestCall
    {
        public IRestResponse LoginSL(Libreria.Domains.Company e, Uri baseUrl = null)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPServiceLayer");

            if (baseUrl == null) baseUrl = new Uri(uriBase);
            var entity = new Login()
            {
                CompanyDB = e.SAPdbName,
                UserName = e.SAPdbUser,
                Password = e.SAPdbPassw
            };

            IRestResponse response = MakeRequest($"{baseUrl}Login", Method.POST, null, null, entity);
            return response;
        }

        public void SignOff(string sessionId, string routeId, Uri baseUrl = null)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPServiceLayer");

            if (baseUrl == null) baseUrl = new Uri(uriBase);
            MakeRequest($"{baseUrl}Logout", Method.POST, sessionId, routeId);
        }
    }
}
