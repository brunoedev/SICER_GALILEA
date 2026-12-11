using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bDashboard
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}DashboardService.svc/");
        }
    }
}
