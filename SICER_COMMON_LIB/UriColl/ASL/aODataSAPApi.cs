using System;

namespace SICER.COMMON.UriColl.ASL
{
    public static class aODataSAPApi
    {
        public static Uri GetUriBaseAddress_oDATA()
        {
            return new Uri($"{Properties.Resources.SBO_UriBaseAddress}oDataSb1M/");
        }
        public static Uri GetUriBaseAddress_o()
        {
            return new Uri($"{Properties.Resources.SBO_UriBaseAddress}oDataSb1V/");
        }

        public static Uri GetUriBaseAddress_API()
        {
            return new Uri($"{Properties.Resources.SBO_UriBaseAddress}ApiSb1/");
        }

        public static Uri GetUriBaseAddress()
        {
            return new Uri(Properties.Resources.SBO_UriBaseAddress);
        }
    }
}
