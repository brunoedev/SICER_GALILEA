using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bReporting
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}ReportingService.svc/");
        }

    }
}
