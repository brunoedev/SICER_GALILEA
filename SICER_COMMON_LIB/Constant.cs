using System;
using System.Web.Script.Serialization;


namespace SICER.COMMON
{
    public class Constant
    {
        public static string GetUri(string entityServices, string entity)
        {
            Uri userbaseAddress = new Uri(string.Format("http://localhost/BSL.WCF.USER/{0}.svc/",entityServices));
            
            UriTemplate t = new UriTemplate(entity, true);

            Uri candidate = new Uri(userbaseAddress.ToString() + entity);

            UriTemplateMatch m1 = t.Match(userbaseAddress, candidate);

            return m1.RequestUri.ToString();
        }
    }
}
