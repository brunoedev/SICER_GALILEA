using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bFundReq
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}FundRequestService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bFundReqMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bFundReqMethodEnum.GetFundRequests:
                    t = new UriTemplate("FundRequest/List/?idFundRequest={idFundRequest}&idCompany={idCompany}&fundName={fundName}&status={status}&idOwnUser={idOwnUser}&dateFrom={dateFrom}&dateTo={dateTo}", true);
                    requestMethod = "GET";
                    break;
                case bFundReqMethodEnum.GetFundRequest:
                    t = new UriTemplate("FundRequest/?id={id}", true);
                    requestMethod = "GET";
                    break;
                case bFundReqMethodEnum.CreateFundReq:
                    t = new UriTemplate("FundRequest", true);
                    requestMethod = "POST";
                    break;
                case bFundReqMethodEnum.UpdateFundReq:
                    t = new UriTemplate("FundRequest");
                    requestMethod = "PUT";
                    break;
                case bFundReqMethodEnum.DeleteFundReq:
                    t = new UriTemplate("FundRequest");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
