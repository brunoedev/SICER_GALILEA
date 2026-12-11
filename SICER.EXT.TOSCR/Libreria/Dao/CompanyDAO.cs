using Newtonsoft.Json;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.UriColl;
using SICER.EXT.TOSCR.Libreria.Exception;
using SICER.EXT.TOSCR.Libreria.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Net;
using System.ServiceModel.Web;

namespace SICER.EXT.TOSCR.Libreria.Dao
{
    public static class CompanyDAO
    {

        public static Company GetCompanyById(int iId, bool bValidateNullResponse = false)
        {
            Company company = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<Company, object>()
                    .ResponseDataGet($"{uriBase}/api/Company/{iId}");

                if (response.IsValid)
                {
                    company = response.Entity;
                }
            }
            catch (System.Exception ex) { }


            if (bValidateNullResponse && company == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.");
            }

            return company;
        }

        public static List<Company> GetSICERCompanies()
        {

            var res = new List<Company>();
            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

                var restResponse = new Helpers.HttpClientApiResult<Company, object>()
                   .ResponseDataGet($"{uriBase}/api/Company/List");

                if (restResponse?.IsValid ?? false)
                {
                    res.AddRange(restResponse.EntityList);
                }
            }
            catch (System.Exception ex) { }

            return res ?? new List<Company>(); ;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bCompanyMethodEnum.GetCompanies, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("", null);
            ////vals.Add("companyName", null);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //companies = JsonConvert.DeserializeObject<List<Company>>(tramaJson);

            //return companies ?? new List<Company>(); ;
        }

        public static List<Company> GetCompaniesByUser(string IdUser)
        {
            
            List<Company> companies = new List<Company>();
            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var restResponse = new HttpClientApiResult<Company, object>()
                   .ResponseDataGet($"{uriBase}/api/Company/GetCompaniesByUser/{IdUser}");

                if (restResponse?.IsValid ?? false)
                {
                    companies.AddRange(restResponse.EntityList);
                }
            }
            catch (System.Exception ex) { }

            return companies ?? new List<Company>(); ;
        }

        public static Company GetCompanySmtpCredentials(int iId, string key)
        {
            Company smtpCredentials = null;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bCompanyMethodEnum.GetCompanySmtpCredentials, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("id", iId.ToString());
            //vals.Add("key", key);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<Company, object>()
                    .ResponseDataGet($"{uriBase}/api/Company/SmtpCredentials?IdCompany={iId}&key={key}");

                if (response.IsValid)
                {
                    smtpCredentials = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            //smtpCredentials = JsonConvert.DeserializeObject<Company>(tramaJson);

            if (smtpCredentials == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.");
            }

            return smtpCredentials;
        }

        public static Company GetCompanySAPCredentials(int iId, string key)
        {
            Company sapCredentials = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<Company, object>()
                    .ResponseDataGet($"{uriBase}/api/Company/SapCredentials?IdCompany={iId}&key={key}");

                if (response.IsValid)
                {
                    sapCredentials = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (sapCredentials == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.");
            }

            return sapCredentials;
        }
    }
}
