using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bFunds
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}FundService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bFundMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bFundMethodEnum.GetFund:
                    t = new UriTemplate("Fund/?id={id}", true);
                    requestMethod = "GET";
                    break;
                case bFundMethodEnum.GetFunds:
                    t = new UriTemplate("Fund/List/?idFund={idFund}&idCompany={idCompany}&status={status}&fundName={fundName}&fundCode={fundCode}&fundType={fundType}&notFundType={notFundType}&idOwnUser={idOwnUser}&dateFrom={dateFrom}&dateTo={dateTo}", true);
                    requestMethod = "GET";
                    break;
                case bFundMethodEnum.CreateFund:
                    t = new UriTemplate("Fund");
                    requestMethod = "POST";
                    break;
                case bFundMethodEnum.DeleteFund:
                    t = new UriTemplate("Fund");
                    requestMethod = "DELETE";
                    break;
                case bFundMethodEnum.UpdateFund:
                    t = new UriTemplate("Fund");
                    requestMethod = "PUT";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
