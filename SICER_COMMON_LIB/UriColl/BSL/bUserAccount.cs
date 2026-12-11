using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bUserAccount
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}UserAccountService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bUserAccountMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bUserAccountMethodEnum.GetUserAccounts:
                    t = new UriTemplate("UserAccount/List/?idUser={idUser}&idCompany={idCompany}&accountCode={accountCode}&currency={currency}", true);
                    requestMethod = "GET";
                    break;
                case bUserAccountMethodEnum.GetUserAccount:
                    t = new UriTemplate("UserAccount/?id={id}", true);
                    requestMethod = "GET";
                    break;
                case bUserAccountMethodEnum.CreateUserAccount:
                    t = new UriTemplate("UserAccount");
                    requestMethod = "POST";
                    break;
                case bUserAccountMethodEnum.UpdateUserAccount:
                    t = new UriTemplate("UserAccount");
                    requestMethod = "PUT";
                    break;
                case bUserAccountMethodEnum.DeleteUserAccount:
                    t = new UriTemplate("UserAccount");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
