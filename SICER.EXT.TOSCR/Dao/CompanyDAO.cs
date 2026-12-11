using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Dao
{
    public static class CompanyDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, bCompanyMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = bCompany.GetUriBaseAddress();
            t = bCompany.GetMethodTemplate(method, out requestMethod);
        }

        public static Company GetCompanyById(int iId/*, bool bValidateNullResponse = false*/)
        {
            Company company = null;
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out js, out baseAddress, out t, bCompanyMethodEnum.GetCompany, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", iId.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            company = js.Deserialize<Company>(tramaJson);

            //if (bValidateNullResponse && company == null)
            //{
            //    //throw new WebFaultException<FundException>(
            //    //   new FundException()
            //    //   {
            //    //       Codigo = "-987",
            //    //       Descripcion = "El objeto " + nameof(Company) + " con ID N° " + iId + " no ha sido identificado.",

            //    //   }, HttpStatusCode.BadRequest);
            //}
            return company;
        }

        public static List<Company> GetSICERCompanies()
        {
            List<Company> companies;
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out js, out baseAddress, out t, bCompanyMethodEnum.GetCompanies, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("companyName", null);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            companies = js.Deserialize<List<Company>>(tramaJson);

            return companies ?? new List<Company>(); ;
        }
    }
}
