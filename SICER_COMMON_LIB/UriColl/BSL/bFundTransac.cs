using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bFundTransac
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}FundTransacService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bFundTransacMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bFundTransacMethodEnum.GetFundTransactions:
                    t = new UriTemplate("FundTransac/List/?id={id}&idCompany={idCompany}&idFund={idFund}&transType={transType}&fundCurr={fundCurr}&operationCode={operationCode}", true);
                    requestMethod = "GET";
                    break;
                case bFundTransacMethodEnum.CreateFundTransac:
                    t = new UriTemplate("FundTransac");
                    requestMethod = "POST";
                    break;
                case bFundTransacMethodEnum.UpdateFundTransac:
                    t = new UriTemplate("FundTransac");
                    requestMethod = "PUT";
                    break;
                case bFundTransacMethodEnum.DeleteFundTransac:
                    t = new UriTemplate("FundTransac");
                    requestMethod = "DELETE";
                    break;
                case bFundTransacMethodEnum.GetPendentsFundTransactions:
                    t = new UriTemplate("FundTransac/Pendents/SAP/?idCompany={idCompany}", true);
                    requestMethod = "GET";
                    break;

                case bFundTransacMethodEnum.GetFundTransacDetails:
                    t = new UriTemplate("FundTransacDet/List/?idFundTransac={idFundTransac}&integrationType={integrationType}&integrationCode={integrationCode}&idExpense={idExpense}&idExpReport={idExpReport}", true);
                    requestMethod = "GET";
                    break;
                case bFundTransacMethodEnum.CreateFundTransacDet:
                    t = new UriTemplate("FundTransacDet");
                    requestMethod = "POST";
                    break;
                case bFundTransacMethodEnum.UpdateFundTransacDet:
                    t = new UriTemplate("FundTransacDet");
                    requestMethod = "PUT";
                    break;
                case bFundTransacMethodEnum.DeleteFundTransacDet:
                    t = new UriTemplate("FundTransacDet");
                    requestMethod = "DELETE";
                    break;
                case bFundTransacMethodEnum.GetCanceledFundTransac:
                    t = new UriTemplate("FundTransac/Canceled/SAP/?idCompany={idCompany}&idFund={idFund}&transSubTypeExcluded={transSubTypeExcluded}", true);
                    requestMethod = "GET";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
