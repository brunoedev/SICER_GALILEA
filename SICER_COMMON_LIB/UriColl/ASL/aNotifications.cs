using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.ASL
{
    public static class aNotifications
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.ASL_UriBaseAddress}NotificationsService.svc/");
        }
        public static UriTemplate GetMethodTemplate(aNotificationMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case aNotificationMethodEnum.SendMail:
                    t = new UriTemplate("sendMail");
                    requestMethod = "POST";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
