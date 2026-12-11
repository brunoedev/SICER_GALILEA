using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.OSL
{
    public static class oFunds
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.OSL_UriBaseAddress}FundMService.svc/");
        }

        public static UriTemplate GetMethodTemplate(oFundMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case oFundMethodEnum.SearchFunds:
                    t = new UriTemplate("fund/search?idCompany={idCompany}&id={id}&status={status}&fundName={fundName}&idOwnUser={idOwnUser}&dateFrom={dateFrom}&dateTo={dateTo}");
                    requestMethod = "GET";
                    break;
                case oFundMethodEnum.RegisterFund:
                    t = new UriTemplate("fund");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.UpdateFund:
                    t = new UriTemplate("fund");
                    requestMethod = "PUT";
                    break;
                case oFundMethodEnum.DeleteFund:
                    t = new UriTemplate("fund");
                    requestMethod = "DELETE";
                    break;
                case oFundMethodEnum.GetFundTransactions:
                    t = new UriTemplate("fund/transac?idFund={idFund}&id={id}");
                    requestMethod = "GET";
                    break;
                case oFundMethodEnum.RegistrerFundTransac:
                    t = new UriTemplate("fund/transac");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.SendFundAlert:
                    t = new UriTemplate("fund/alert");
                    requestMethod = "POST";
                    break;

                case oFundMethodEnum.SearchTpFunds:
                    t = new UriTemplate("tpFund/search?idCompany={idCompany}&id={id}&status={status}&fundName={fundName}&idOwnUser={idOwnUser}&dateFrom={dateFrom}&dateTo={dateTo}");
                    requestMethod = "GET";
                    break;
                case oFundMethodEnum.RegisterTpFund:
                    t = new UriTemplate("tpFund");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.UpdateTpFund:
                    t = new UriTemplate("tpFund");
                    requestMethod = "PUT";
                    break;
                case oFundMethodEnum.DeleteTpFund:
                    t = new UriTemplate("tpFund");
                    requestMethod = "DELETE";
                    break;

                case oFundMethodEnum.CommitTpBalance:
                    t = new UriTemplate("tpFund/commit?id={id}&commitBalance={commitBalance}&currCode={currCode}&exchangeRate={exchangeRate}");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.UncommitTpBalance:
                    t = new UriTemplate("tpFund/uncommit?id={id}&commitBalance={commitBalance}&currCode={currCode}&exchangeRate={exchangeRate}");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.GetTpFundTransactions:
                    t = new UriTemplate("tpFund/transac?idTpFund={idTpFund}&id={id}");
                    requestMethod = "PUT";
                    break;
                case oFundMethodEnum.RegistrerTpFundTransac:
                    t = new UriTemplate("tpFund/transac");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.TransferTpFund:
                    t = new UriTemplate("tpFund/transfer");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.ReturnTpFund:
                    t = new UriTemplate("tpFund/return");
                    requestMethod = "POST";
                    break;

                case oFundMethodEnum.SearchFundRequests:
                    t = new UriTemplate("fundRequest/search?idCompany={idCompany}&id={id}&status={status}&fundReqName={fundReqName}&idOwnUser={idOwnUser}&dateFrom={dateFrom}&dateTo={dateTo}");
                    requestMethod = "GET";
                    break;
                case oFundMethodEnum.RegisterFundRequest:
                    t = new UriTemplate("fundRequest");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.UpdateFundRequest:
                    t = new UriTemplate("fundRequest");
                    requestMethod = "PUT";
                    break;
                case oFundMethodEnum.DeleteFundRequest:
                    t = new UriTemplate("fundRequest");
                    requestMethod = "DELETE";
                    break;
                case oFundMethodEnum.SendFundRequest:
                    t = new UriTemplate("requestModel/send");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.RejectFundRequest:
                    t = new UriTemplate("requestModel/reject");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.CancelFundRequest:
                    t = new UriTemplate("fundRequest/cancel");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.CloseFundRequest:
                    t = new UriTemplate("fundRequest/close");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.RegisterFundRefundWithExpenses:
                    t = new UriTemplate("FundRefund/WithExpenses");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.ExecuteFundRefund:
                    t = new UriTemplate("FundRefund/Execute");
                    requestMethod = "POST";
                    break;
                case oFundMethodEnum.UpdateFundRefund:
                    t = new UriTemplate("FundRefund");
                    requestMethod = "PUT";
                    break;
                case oFundMethodEnum.DeleteFundRefund:
                    t = new UriTemplate("FundRefund");
                    requestMethod = "DELETE";
                    break;
                default:
                    throw new Exception("No se ha implementado un Uritemplate de retorno para la enumeración seleccionada.");
            }
            return t;
        }
    }
}
