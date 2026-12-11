using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bSeriesNumber
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}SeriesNumberService.svc/");
        }
    }
}
