using SICER.COMMON.Enums.UriColl;
using System;

namespace SICER.COMMON.UriColl.BSL
{
    public class bCompany
    {
        public static Uri GetUriBaseAddress()
        {
            //return new Uri("http://localhost:8036/api/");
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}CompanyService.svc/");
        }

        public static UriTemplate GetMethodTemplate(bCompanyMethodEnum method, out string requestMethod)
        {
            requestMethod = string.Empty;
            UriTemplate t = null;
            switch (method)
            {
                case bCompanyMethodEnum.GetCompanies:
                    t = new UriTemplate("Company/List/?companyName={companyName}");
                    //t = new UriTemplate("Company/List");
                    requestMethod = "GET";
                    break;
                case bCompanyMethodEnum.GetCompaniesByUser:
                    t = new UriTemplate("Company/ListByUser/?idUser={idUser}");
                    requestMethod = "GET";
                    break;
                case bCompanyMethodEnum.GetCompany:
                    t = new UriTemplate("Company/?id={id}");
                    requestMethod = "GET";
                    break;
                case bCompanyMethodEnum.CreateCompany:
                    t = new UriTemplate("Company");
                    requestMethod = "POST";
                    break;
                case bCompanyMethodEnum.UpdateCompany:
                    t = new UriTemplate("Company");
                    requestMethod = "PUT";
                    break;
                case bCompanyMethodEnum.DeleteCompany:
                    t = new UriTemplate("Company");
                    requestMethod = "DELETE";
                    break;
                case bCompanyMethodEnum.GetCompanySmtpCredentials:
                    t = new UriTemplate("Company/Smtp/?id={id}&key={key}");
                    requestMethod = "GET";
                    break;
                case bCompanyMethodEnum.GetCompanySAPCredentials:
                    t = new UriTemplate("Company/SAP/?id={id}&key={key}");
                    requestMethod = "GET";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
