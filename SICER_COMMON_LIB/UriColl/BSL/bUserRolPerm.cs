using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bUserRolPerm
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}UserRolPermService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bUserRolPermMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;

            switch (method)
            {
                case bUserRolPermMethodEnum.GetUserRolPerms:
                    t = new UriTemplate("UserRolPerm/List/?idCompany={idCompany}&idUser={idUser}&idRol={idRol}&idPerm={idPerm}", true);
                    requestMethod = "GET";
                    break;
                case bUserRolPermMethodEnum.GetUserRolPerm:
                    t = new UriTemplate("UserRolPerm/?id={id}", true);
                    requestMethod = "GET";
                    break;

                case bUserRolPermMethodEnum.CreateUserRolPerm:
                    t = new UriTemplate("UserRolPerm");
                    requestMethod = "POST";
                    break;
                case bUserRolPermMethodEnum.UpdateUserRolPerm:
                    t = new UriTemplate("UserRolPerm");
                    requestMethod = "PUT";
                    break;
                case bUserRolPermMethodEnum.DeleteUserRolPerm:
                    t = new UriTemplate("UserRolPerm");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
