using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bFundRefund
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}FundRefundService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bFundRefundMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bFundRefundMethodEnum.GetFundRefund:
                    t = new UriTemplate("FundRefund/?id={id}", true);
                    requestMethod = "GET";
                    break;
                case bFundRefundMethodEnum.GetFundRefunds:
                    t = new UriTemplate("FundRefund/List/?idFundRefund={idFundRefund}&idCompany={idCompany}&idFund={idFund}&fndRfndName={fndRfndName}&dateFrom={dateFrom}&dateTo={dateTo}", true);
                    requestMethod = "GET";
                    break;
                case bFundRefundMethodEnum.CreateFundRefund:
                    t = new UriTemplate("FundRefund");
                    requestMethod = "POST";
                    break;
                case bFundRefundMethodEnum.DeleteFundRefund:
                    t = new UriTemplate("FundRefund");
                    requestMethod = "DELETE";
                    break;
                case bFundRefundMethodEnum.UpdateFundRefund:
                    t = new UriTemplate("FundRefund");
                    requestMethod = "PUT";
                    break;
                case bFundRefundMethodEnum.CreateFundRefundWithExpenses:
                    t = new UriTemplate("FundRefund/Transaction");
                    requestMethod = "POST";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
