using SICER.COMMON.Enums.UriColl;
using System;


namespace SICER.COMMON.UriColl.OSL
{
    public static class oExpReport
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.OSL_UriBaseAddress}ExpReportMService.svc/");
        }
        public static UriTemplate GetMethodTemplate(oExpReportMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;

            switch (method)
            {
                case oExpReportMethodEnum.SearchExpense:
                    t = new UriTemplate("expense?idCompany={idCompany}&idPolicy={idPolicy}&idExpReport={idExpReport}&idFundRefund={idFundRefund}&idBPartner={idBPartner}&docType={docType}&docSubType={docSubType}&status={status}&dateFrom={dateFrom}&dateTo={dateTo}");
                    requestMethod = "GET";
                    break;
                case oExpReportMethodEnum.RegisterExpense:
                    t = new UriTemplate("expense");
                    requestMethod = "POST";
                    break;
                case oExpReportMethodEnum.UpdateExpense:
                    t = new UriTemplate("expense");
                    requestMethod = "PUT";
                    break;
                case oExpReportMethodEnum.DeleteExpense:
                    t = new UriTemplate("expense");
                    requestMethod = "DELETE";
                    break;
                case oExpReportMethodEnum.CancelExpense:
                    t = new UriTemplate("expense");
                    requestMethod = "POST";
                    break;
                case oExpReportMethodEnum.RecordExpenseReview:
                    t = new UriTemplate("expense/review");
                    break;


                case oExpReportMethodEnum.SearchExpReport:
                    t = new UriTemplate("expReport?idCompany={idCompany}&idPolicy={IdPolicy}&idFund={idFund}&idBPartner={idBPartner}&type={type}&title={title}&reportNbr={reportNbr}&status={status}&dateFrom={dateFrom}&dateTo={dateTo}");
                    requestMethod = "GET";
                    break;
                case oExpReportMethodEnum.RegisterExpReport:
                    t = new UriTemplate("expReport");
                    requestMethod = "POST";
                    break;
                case oExpReportMethodEnum.UpdateExpReport:
                    t = new UriTemplate("expReport");
                    requestMethod = "PUT";
                    break;
                case oExpReportMethodEnum.DeleteExpReport:
                    t = new UriTemplate("expReport");
                    requestMethod = "DELETE";
                    break;
                case oExpReportMethodEnum.SendExpReport:
                    t = new UriTemplate("expReport/send?id={id}");
                    requestMethod = "POST";
                    break;
                case oExpReportMethodEnum.CancelExpReport:
                    t = new UriTemplate("expReport/cancel");
                    requestMethod = "POST";
                    break;
                case oExpReportMethodEnum.CloseExpReport:
                    t = new UriTemplate("expReport/close");
                    requestMethod = "POST";
                    break;
                default:
                    throw new Exception("No se ha implementado un Uritemplate de retorno para la enumeración seleccionada.");
            }
            return t;
        }
    }
}
