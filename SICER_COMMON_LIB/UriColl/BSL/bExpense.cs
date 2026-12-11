using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bExpense
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}ExpenseService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bExpenseMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bExpenseMethodEnum.GetExpenses:
                    t = new UriTemplate("Expense/List/?idExpense={idExpense}&idCompany={idCompany}&idPolicy={idPolicy}&idExpReport={idExpReport}&idFundRefund={idFundRefund}&idBPartner={idBPartner}&idUser={idUser}&docType={docType}&docSubType={docSubType}&status={status}&dateFrom={dateFrom}&dateTo={dateTo}", true);
                    requestMethod = "GET";
                    break;
                case bExpenseMethodEnum.GetExpense:
                    t = new UriTemplate("Expense/?id={id}");
                    requestMethod = "GET";
                    break;
                case bExpenseMethodEnum.CreateExpense:
                    t = new UriTemplate("Expense");
                    requestMethod = "POST";
                    break;
                case bExpenseMethodEnum.UpdateExpense:
                    t = new UriTemplate("Expense");
                    requestMethod = "PUT";
                    break;
                case bExpenseMethodEnum.DeleteExpense:
                    t = new UriTemplate("Expense");
                    requestMethod = "DELETE";
                    break;
                case bExpenseMethodEnum.GetPendentsExpenseToSAP:
                    t = new UriTemplate("Expense/Pendents/SAP/?idCompany={idCompany}&idExpReport={idExpReport}");
                    requestMethod = "GET";
                    break;
                case bExpenseMethodEnum.GetCanceledExpensesToSAP:
                    t = new UriTemplate("Expense/Canceled/SAP/?idCompany={idCompany}");
                    requestMethod = "GET";
                    break;
                case bExpenseMethodEnum.GetExpensesById:
                    t = new UriTemplate("Expense/ListById");
                    requestMethod = "POST";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
