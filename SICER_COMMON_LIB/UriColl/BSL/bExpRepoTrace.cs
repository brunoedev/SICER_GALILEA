using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bExpRepoTrace
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}ExpReportTraceService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bExpRepoTraceMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bExpRepoTraceMethodEnum.GetExpRepoTraces:
                    t = new UriTemplate("ExpRepoTrace/List/?id={id}&idExpReport={idExpReport}&status={status}", true);
                    requestMethod = "GET";
                    break;
                case bExpRepoTraceMethodEnum.CreateExpRepoTrace:
                    t = new UriTemplate("ExpRepoTrace");
                    requestMethod = "POST";
                    break;
                case bExpRepoTraceMethodEnum.UpdateExpRepoTrace:
                    t = new UriTemplate("ExpRepoTrace");
                    requestMethod = "PUT";
                    break;
                case bExpRepoTraceMethodEnum.DeleteExpRepoTrace:
                    t = new UriTemplate("ExpRepoTrace");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
