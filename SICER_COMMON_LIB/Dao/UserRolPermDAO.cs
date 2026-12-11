using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;

namespace SICER.COMMON.Dao
{
    public static class UserRolPermDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bUserRolPermMethodEnum method, out string requestMethod)
        {
            baseAddress = bUserRolPerm.GetUriBaseAddress();
            t = bUserRolPerm.GetMethodTemplate(method, out requestMethod);
        }
    }
}
