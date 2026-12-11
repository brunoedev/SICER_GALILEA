using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bTpFundTransac
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}TpFundTransacService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bTpFundTransacMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bTpFundTransacMethodEnum.GetTpFundTransacs:
                    t = new UriTemplate("TpFundTransac/List/?idCompany={idCompany}&idTpFund={idTpFund}&operationCode={operationCode}&integrationCode={integrationCode}", true);
                    requestMethod = "GET";
                    break;
                case bTpFundTransacMethodEnum.CreateTpFundTransac:
                    t = new UriTemplate("TpFundTransac");
                    requestMethod = "POST";
                    break;
                case bTpFundTransacMethodEnum.UpdateTpFundTransac:
                    t = new UriTemplate("TpFundTransac");
                    requestMethod = "PUT";
                    break;
                case bTpFundTransacMethodEnum.DeleteTpFundTransac:
                    t = new UriTemplate("TpFundTransac");
                    requestMethod = "DELETE";
                    break;
                case bTpFundTransacMethodEnum.GetPendentsTpFundTransactions:
                    t = new UriTemplate("TpFundTransac/Pendents/SAP/?idCompany={idCompany}", true);
                    requestMethod = "GET";
                    break;

                case bTpFundTransacMethodEnum.GetTpFundTransDet:
                    t = new UriTemplate("TpFundTransDet/List/?idTpFundTransac={idTpFundTransac}", true);
                    requestMethod = "GET";
                    break;
                case bTpFundTransacMethodEnum.CreateTpFundTransDet:
                    t = new UriTemplate("TpFundTransDet");
                    requestMethod = "POST";
                    break;
                case bTpFundTransacMethodEnum.UpdateTpFundTransDet:
                    t = new UriTemplate("TpFundTransDet");
                    requestMethod = "PUT";
                    break;
                case bTpFundTransacMethodEnum.DeleteTpFundTransDet:
                    t = new UriTemplate("TpFundTransDet");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
