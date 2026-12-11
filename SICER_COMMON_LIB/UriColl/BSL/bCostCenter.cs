using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bCostCenter
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}CostCenterService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bCostCenterMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bCostCenterMethodEnum.GetCostCenter:
                    t = new UriTemplate("CostCenter/List/?idCompany={idCompany}&prcName={prcName}&dimCode={dimCode}");
                    requestMethod = "GET";
                    break;
                case bCostCenterMethodEnum.GetCostCenters:
                    t = new UriTemplate("CostCenter/?id={id}");
                    requestMethod = "GET";
                    break;
                case bCostCenterMethodEnum.CreateCostCenter:
                    t = new UriTemplate("CostCenter");
                    requestMethod = "POST";
                    break;
                case bCostCenterMethodEnum.UpdateCostCenter:
                    t = new UriTemplate("CostCenter");
                    requestMethod = "PUT";
                    break;
                case bCostCenterMethodEnum.DeleteCostCenter:
                    t = new UriTemplate("CostCenter");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
