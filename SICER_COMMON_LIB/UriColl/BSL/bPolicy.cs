using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bPolicy
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}PolicyService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bPolicyMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bPolicyMethodEnum.GetPolicies:
                    t = new UriTemplate("Policy/List/?idCompany={idCompany}&type={type}&name={name}&isTpFundPolicy={isTpFundPolicy}&hasWorkflow={hasWorkflow}&acctCode={acctCode}&currency={currency}", true);
                    requestMethod = "GET";
                    break;
                case bPolicyMethodEnum.GetPolicy:
                    t = new UriTemplate("Policy/?id={id}", true);
                    requestMethod = "GET";
                    break;
                case bPolicyMethodEnum.CreatePolicy:
                    t = new UriTemplate("Policy");
                    requestMethod = "POST";
                    break;
                case bPolicyMethodEnum.DeletePolicy:
                    t = new UriTemplate("Policy");
                    requestMethod = "DELETE";
                    break;
                case bPolicyMethodEnum.UpdatePolicy:
                    t = new UriTemplate("Policy");
                    requestMethod = "PUT";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
