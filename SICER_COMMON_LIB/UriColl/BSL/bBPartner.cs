using SICER.COMMON.Enums.UriColl;
using System;


namespace SICER.COMMON.UriColl.BSL
{
    public static class bBPartner
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}BPartnerService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bBpartnerMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bBpartnerMethodEnum.GetBPartners:
                    t = new UriTemplate("BPartner/List/?idCompany={idCompany}&cardName={cardName}&cardCode={cardCode}&cardType={cardType}&cmpPrivate={cmpPrivate}");
                    requestMethod = "GET";
                    break;
                case bBpartnerMethodEnum.GetBPartner:
                    t = new UriTemplate("BPartner/?id={id}");
                    requestMethod = "GET";
                    break;
                case bBpartnerMethodEnum.CreateBPartner:
                    t = new UriTemplate("BPartner");
                    requestMethod = "POST";
                    break;
                case bBpartnerMethodEnum.UpdateBPartner:
                    t = new UriTemplate("BPartner");
                    requestMethod = "PUT";
                    break;
                case bBpartnerMethodEnum.DeleteBPartner:
                    t = new UriTemplate("BPartner");
                    requestMethod = "DELETE";
                    break;
                case bBpartnerMethodEnum.GetPendentsBPartnerToSAP:
                    t = new UriTemplate("BPartner/Pendents/SAP/?idCompany={idCompany}");
                    requestMethod = "GET";
                    break;
                default:
                    break;
            }
            return t;
        }

    }
}
