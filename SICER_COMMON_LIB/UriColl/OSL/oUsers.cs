using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.OSL
{
    public static class oUsers
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.OSL_UriBaseAddress}UserMService.svc");
        }
        public static UriTemplate GetMethodTemplate(oUserMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case oUserMethodEnum.SearchUser:
                    t = new UriTemplate("user/search/?idCompany={idCompany}&id={id}&employCode={employCode}&name={name}/email={email}");
                    requestMethod = "GET";
                    break;
                case oUserMethodEnum.ValidateLogin:
                    t = new UriTemplate("user/auth/?codeOrEmail={codeOrEmail}&password={password}");
                    requestMethod = "GET";
                    break;
                case oUserMethodEnum.RegisterUser:
                    t = new UriTemplate("user");
                    requestMethod = "POST";
                    break;
                case oUserMethodEnum.ResetPassword:
                    t = new UriTemplate("user/reset/?email={email}");
                    requestMethod = "POST";
                    break;
                case oUserMethodEnum.UpdateUser:
                    t = new UriTemplate("user");
                    requestMethod = "PUT";
                    break;
                case oUserMethodEnum.ChangePassword:
                    t = new UriTemplate("user/change");
                    requestMethod = "PUT";
                    break;
                case oUserMethodEnum.DeleteUser:
                    t = new UriTemplate("user");
                    requestMethod = "DELETE";
                    break;
                default:
                    throw new Exception("No se ha implementado un Uritemplate de retorno para la enumeración seleccionada.");
            }
            return t;
        }
    }
}
