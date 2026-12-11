using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bUsers
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}UserService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bUserMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bUserMethodEnum.GetUsers:
                    t = new UriTemplate("User/List/?idCompany={idCompany}&id={id}&employCode={employCode}&name={name}&email={email}");
                    requestMethod = "GET";
                    break;
                case bUserMethodEnum.GetUserByCodeOrEmail:
                    t = new UriTemplate("User/Login/{codeOrEmail}");
                    requestMethod = "GET";
                    break;
                case bUserMethodEnum.GetUserByRolCompany:
                    t = new UriTemplate("User/ListByRol/?idCompany={idCompany}&idRol={idRol}");
                    requestMethod = "GET";
                    break;
                case bUserMethodEnum.GetUser:
                    t = new UriTemplate("User/?id={id}");
                    requestMethod = "GET";
                    break;
                case bUserMethodEnum.CreateUser:
                    t = new UriTemplate("User");
                    requestMethod = "POST";
                    break;
                case bUserMethodEnum.UpdateUser:
                    t = new UriTemplate("User");
                    requestMethod = "PUT";
                    break;
                case bUserMethodEnum.DeleteUser:
                    t = new UriTemplate("User");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
