using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bTpFunds
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}TpFundService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bTpFundMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bTpFundMethodEnum.GetTpFunds:
                    t = new UriTemplate("TpFund/List/?idCompany={idCompany}&idPolicy={idPolicy}&tpFundCode={tpFundCode}&tpFundName={tpFundName}&idBPartner={idBPartner}&orderCode={orderCode}", true);
                    requestMethod = "GET";
                    break;
                case bTpFundMethodEnum.GetTpFund:
                    t = new UriTemplate("TpFund/?id={id}", true);
                    requestMethod = "GET";
                    break;
                case bTpFundMethodEnum.CreateTpFund:
                    t = new UriTemplate("TpFund");
                    requestMethod = "POST";
                    break;
                case bTpFundMethodEnum.DeleteTpFund:
                    t = new UriTemplate("TpFund");
                    requestMethod = "DELETE";
                    break;
                case bTpFundMethodEnum.UpdateTpFund:
                    t = new UriTemplate("TpFund");
                    requestMethod = "PUT";
                    break;
                //case bTpFundMethodEnum.GetAsyncListTpFund:
                //    break;
                default:
                    break;
            }
            return t;
        }
    }
}
