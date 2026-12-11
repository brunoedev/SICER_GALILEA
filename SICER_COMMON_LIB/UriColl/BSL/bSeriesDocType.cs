using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bSeriesDocType
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}SeriesDocTypeService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bSeriesDocTypeMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bSeriesDocTypeMethodEnum.GetSeriesDocType:
                    t = new UriTemplate("SeriesDocType/List/?id={id}&idPolicy={idPolicy}&docType={docType}&docSubType={docSubType}", true);
                    requestMethod = "GET";
                    break;
                case bSeriesDocTypeMethodEnum.CreateSeriesDocType:
                    t = new UriTemplate("SeriesDocType");
                    requestMethod = "POST";
                    break;
                case bSeriesDocTypeMethodEnum.DeleteSeriesDocType:
                    t = new UriTemplate("SeriesDocType");
                    requestMethod = "DELETE";
                    break;
                case bSeriesDocTypeMethodEnum.UpdateSeriesDocType:
                    t = new UriTemplate("SeriesDocType");
                    requestMethod = "PUT";
                    break;
                default:
                    break;
            }
            return t;
        }

    }
}
