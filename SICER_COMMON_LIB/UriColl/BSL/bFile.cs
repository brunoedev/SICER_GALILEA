using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bFile
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}FileService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bFileMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bFileMethodEnum.GetFiles:
                    t = new UriTemplate("File/List/?idCompany={idCompany}&idExpense={idExpense}&idExReport={idExReport}", true);
                    requestMethod = "GET";
                    break;
                case bFileMethodEnum.GetFile:
                    t = new UriTemplate("File/?id={id}", true);
                    requestMethod = "GET";
                    break;
                case bFileMethodEnum.CreateFile:
                    t = new UriTemplate("File");
                    requestMethod = "POST";
                    break;
                case bFileMethodEnum.DeleteFile:
                    t = new UriTemplate("File");
                    requestMethod = "DELETE";
                    break;
                case bFileMethodEnum.UpdateFile:
                    t = new UriTemplate("File");
                    requestMethod = "PUT";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
