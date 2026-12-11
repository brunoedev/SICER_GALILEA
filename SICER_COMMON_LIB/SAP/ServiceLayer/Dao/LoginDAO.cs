using RestSharp;
using SICER.COMMON.SAP.Commons;
using SICER.COMMON.SAP.ServiceLayer.Domains;
using System;

namespace SICER.COMMON.SAP.ServiceLayer.Dao
{
    public class LoginDAO : RestCall
    {
        public IRestResponse LoginSL(COMMON.Domains.Company e, Uri baseUrl = null)
        {
            if (baseUrl == null) baseUrl = UriColl.ASL.aSAPServiceLayer.GetUriBaseAddress();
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
            if (baseUrl == null) baseUrl = UriColl.ASL.aSAPServiceLayer.GetUriBaseAddress();
            MakeRequest($"{baseUrl}Logout", Method.POST, sessionId, routeId);
        }
    }
}
