using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bTax
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}TaxService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bTaxMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bTaxMethodEnum.GetTaxes:
                    t = new UriTemplate("Tax/List/?id={id}&idPolicy={idPolicy}&taxcode={taxcode}&taxname={taxname}", true);
                    requestMethod = "GET";
                    break;
                case bTaxMethodEnum.CreateTax:
                    t = new UriTemplate("Tax");
                    requestMethod = "POST";
                    break;
                case bTaxMethodEnum.UpdateTax:
                    t = new UriTemplate("Tax");
                    requestMethod = "PUT";
                    break;
                case bTaxMethodEnum.DeleteTax:
                    t = new UriTemplate("Tax");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }

    }
}
