using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bActivity
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}ActivityService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bActivityMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bActivityMethodEnum.CreateActivity:
                    t = new UriTemplate("Activity");
                    requestMethod = "POST";
                    break;
                case bActivityMethodEnum.UpdateActivity:
                    t = new UriTemplate("Activity");
                    requestMethod = "PUT";
                    break;
                case bActivityMethodEnum.DeleteActivity:
                    t = new UriTemplate("Activity");
                    requestMethod = "DELETE";
                    break;
                case bActivityMethodEnum.HideActivity:
                    t = new UriTemplate("Activity");
                    requestMethod = "POST";
                    break;
                case bActivityMethodEnum.GetActivities:
                    t = new UriTemplate("Activity/List/?idCompany={idCompany}&activityType={activityType}&objectType={objectType}&objectSubType={objectSubType}&objectID={objectID}&executionDate={executionDate}&isHidden={isHidden}");
                    requestMethod = "GET";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
