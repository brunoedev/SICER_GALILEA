using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bFundReqTrace
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}FundReqTraceService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bFundReqTraceMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bFundReqTraceMethodEnum.GetFundReqTraces:
                    t = new UriTemplate("FundReqTrace/List/?id={id}&iduser={iduser}&idFundRequest={idFundRequest}", true);
                    requestMethod = "GET";
                    break;
                case bFundReqTraceMethodEnum.CreateFundReqTrace:
                    t = new UriTemplate("fundReqTrace");
                    requestMethod = "POST";
                    break;
                case bFundReqTraceMethodEnum.UpdateFundReqTrace:
                    t = new UriTemplate("fundReqTrace");
                    requestMethod = "PUT";
                    break;
                case bFundReqTraceMethodEnum.DeleteFundReqTrace:
                    t = new UriTemplate("fundReqTrace");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
