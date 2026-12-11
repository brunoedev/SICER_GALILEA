using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bPermission
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}PermissionService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bPermissionMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bPermissionMethodEnum.GetPermissions:
                    t = new UriTemplate("permissions/");
                    requestMethod = "GET";
                    break;

                default:
                    break;
            }
            return t;
        }
    }
}
