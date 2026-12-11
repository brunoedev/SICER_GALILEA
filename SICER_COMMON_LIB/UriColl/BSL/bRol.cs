using SICER.COMMON.Enums.UriColl;
using System;


namespace SICER.COMMON.UriColl.BSL
{
    public static class bRol
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}RolService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bRolMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bRolMethodEnum.GetRoles:
                    //t = new UriTemplate("User/{id=*}/{employCode=*}/{name=*}/{email=*}");
                    t = new UriTemplate("roles/");
                    requestMethod = "GET";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
