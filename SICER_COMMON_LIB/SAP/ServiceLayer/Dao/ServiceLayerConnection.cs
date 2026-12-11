using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.ServiceLayer.Domains;
using System;
using System.Net;

namespace SICER.COMMON.SAP.ServiceLayer.Dao
{
    public class ServiceLayerConnection : RestCall, IDisposable
    {
        public string SessionId;
        public Uri BaseUrl;

        public ServiceLayerConnection(string CompanyDB, string UserName, string Password, string SessionId = null)
        {
            if (string.IsNullOrEmpty(SessionId))
            {
                BaseUrl = UriColl.ASL.aSAPServiceLayer.GetUriBaseAddress();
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
            if (BaseUrl == null) BaseUrl = UriColl.ASL.aSAPServiceLayer.GetUriBaseAddress();
            MakeRequest($"{BaseUrl}Logout", Method.POST, SessionId/*, routeId*/);
            SessionId = null;
            BaseUrl = null;
        }
    }
}
