using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bExpReport
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}ExpReportService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bExpReportMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bExpReportMethodEnum.GetExpReports:
                    t = new UriTemplate("ExpReport/List/?idExpReport={idExpReport}&idCompany={idCompany}&idPolicy={IdPolicy}&idFund={idFund}&idBPartner={idBPartner}&type={type}&title={title}&reportNbr={reportNbr}&status={status}&dateFrom={dateFrom}&dateTo={dateTo}", true);
                    requestMethod = "GET";
                    break;
                case bExpReportMethodEnum.GetExpReport:
                    t = new UriTemplate("ExpReport/?id={id}");
                    requestMethod = "GET";
                    break;
                case bExpReportMethodEnum.CreateExpReport:
                    t = new UriTemplate("ExpReport");
                    requestMethod = "POST";
                    break;
                case bExpReportMethodEnum.UpdateExpReport:
                    t = new UriTemplate("ExpReport");
                    requestMethod = "PUT";
                    break;
                case bExpReportMethodEnum.DeleteExpReport:
                    t = new UriTemplate("ExpReport");
                    requestMethod = "DELETE";
                    break;
                case bExpReportMethodEnum.GetPendentsExpReportToSAP:
                    t = new UriTemplate("ExpReport/Pendents/SAP/?idCompany={idCompany}");
                    requestMethod = "GET";
                    break;
                case bExpReportMethodEnum.CreateExpReportWithExpenses:
                    t = new UriTemplate("ExpReport/Transaction");
                    requestMethod = "POST";
                    break;
                case bExpReportMethodEnum.UpdateExpReportWithExpenses:
                    t = new UriTemplate("ExpReport/Transaction");
                    requestMethod = "PUT";
                    break;
                case bExpReportMethodEnum.GetCanceledExpReportsToSAP:
                    t = new UriTemplate("ExpReport/Canceled/SAP/?idCompany={idCompany}");
                    requestMethod = "GET";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
