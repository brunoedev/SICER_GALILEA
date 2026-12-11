using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bExpTrace
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}ExpenseTraceService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bExpTraceMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bExpTraceMethodEnum.GetExpTrace:
                    t = new UriTemplate("ExpTrace/List/?id={id}&idExpense={idExpense}&idUser={idUser}", true);
                    requestMethod = "GET";
                    break;
                case bExpTraceMethodEnum.CreateExpTrace:
                    t = new UriTemplate("ExpTrace", true);
                    requestMethod = "POST";
                    break;
                case bExpTraceMethodEnum.UpdateExpTrace:
                    t = new UriTemplate("ExpTrace");
                    requestMethod = "PUT";
                    break;
                case bExpTraceMethodEnum.DeleteExpTrace:
                    t = new UriTemplate("ExpTrace");
                    requestMethod = "DELETE";
                    break;
                case bExpTraceMethodEnum.GetExpTraces:
                    t = new UriTemplate("ExpTrace/List/?id={id}&idExpense={idExpense}&idUser={idUser}", true);
                    requestMethod = "GET";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
