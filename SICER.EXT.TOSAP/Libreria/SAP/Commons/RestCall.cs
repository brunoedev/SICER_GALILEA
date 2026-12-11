using Newtonsoft.Json;
using RestSharp;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace SICER.EXT.TOSAP.Libreria.SAP.Commons
{
    public class RestCall
    {
        public static IRestResponse MakeRequest(string urlRequest, Method method, string sessionID = null, string routeID = null, object body = null, bool? addHeader = null, string jsonBody = null)
        {
            var res = new RestClient(urlRequest);
            ServicePointManager.ServerCertificateValidationCallback = MyCertHandler;

            var request = new RestRequest(method);

            if (sessionID != null)
                request.AddCookie("B1SESSION", sessionID);

            if (routeID != null)
                request.AddCookie("ROUTEID", routeID);


            if (body != null)
            {
                var json = JsonConvert.SerializeObject(body
                       , Formatting.None
                       , new JsonSerializerSettings
                       {
                           NullValueHandling = NullValueHandling.Ignore
                       });

                //var elem = new JavaScriptSerializer().Serialize(json);
                //Console.Write(elem);
                //Console.Read();

                //request.AddJsonBody(json);
                request.AddParameter("application/json", json, ParameterType.RequestBody);
            }

            if (jsonBody != null)
            {
                request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
            }

            if (addHeader != null && (bool)addHeader)
                request.AddHeader("Prefer", "odata.maxpagesize=0");

            IRestResponse response = res.Execute(request);
            return response;
        }

        static bool MyCertHandler(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors error)
        {
            // Ignore errors
            return true;
        }

    }
}
