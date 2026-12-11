using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public static class bCurrency
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}CurrencyService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bCurrencyMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bCurrencyMethodEnum.GetCurrencies:
                    t = new UriTemplate("Currency/List/?idCompany={idCompany}&currCode={currCode}&currName={currName}&iSOCurrCod={iSOCurrCod}");
                    requestMethod = "GET";
                    break;
                case bCurrencyMethodEnum.GetCurrency:
                    t = new UriTemplate("Currency/?id={id}");
                    requestMethod = "GET";
                    break;
                case bCurrencyMethodEnum.CreateCurrency:
                    t = new UriTemplate("Currency");
                    requestMethod = "POST";
                    break;
                case bCurrencyMethodEnum.UpdateCurrency:
                    t = new UriTemplate("Currency");
                    requestMethod = "PUT";
                    break;
                case bCurrencyMethodEnum.DeleteCurrency:
                    t = new UriTemplate("Currency");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
