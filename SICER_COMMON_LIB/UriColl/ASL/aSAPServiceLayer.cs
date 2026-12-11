using System;

namespace SICER.COMMON.UriColl.ASL
{
    public static class aSAPServiceLayer
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri(Properties.Resources.SAPServiceLayer);
        }
    }
}
