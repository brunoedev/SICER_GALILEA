using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains;
using System;
using System.Configuration;
using System.Net;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Dao
{
    public class ServiceLayerConnection : RestCall, IDisposable
    {
        public string SessionId;
        public Uri BaseUrl;

        public ServiceLayerConnection(string CompanyDB, string UserName, string Password, string SessionId = null)
        {
            if (string.IsNullOrEmpty(SessionId))
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPServiceLayer");
                BaseUrl = new Uri(uriBase);
                var entity = new Login()
                {
                    CompanyDB = CompanyDB,
                    UserName = UserName,
                    Password = Password
                };

                IRestResponse iRestResponse = MakeRequest($"{BaseUrl}Login", Method.POST, null, null, entity);
                if (iRestResponse.StatusCode == HttpStatusCode.OK)
                {
                    this.SessionId = iRestResponse.Cookies[0].Value;
                }
                else
                {
                    throw new System.Exception($"Fail to get DB Credentials from SLD: {iRestResponse.ErrorMessage}");
                }
            }
        }

        public void Dispose()
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPServiceLayer");

            if (BaseUrl == null) BaseUrl = new Uri(uriBase);
            MakeRequest($"{BaseUrl}Logout", Method.POST, SessionId/*, routeId*/);
            SessionId = null;
            BaseUrl = null;
        }
    }
}
