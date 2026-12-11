using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bAddField
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}AddFieldService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bAddFieldMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bAddFieldMethodEnum.GetAddFields:
                    t = new UriTemplate("AddField/List/?idPolicy={idPolicy}");
                    requestMethod = "GET";
                    break;
                case bAddFieldMethodEnum.GetAddField:
                    t = new UriTemplate("AddField/?id={id}");
                    requestMethod = "GET";
                    break;
                case bAddFieldMethodEnum.CreateAddField:
                    t = new UriTemplate("AddField");
                    requestMethod = "POST";
                    break;
                case bAddFieldMethodEnum.UpdateAddField:
                    t = new UriTemplate("AddField");
                    requestMethod = "PUT";
                    break;
                case bAddFieldMethodEnum.DeleteAddField:
                    t = new UriTemplate("AddField");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
