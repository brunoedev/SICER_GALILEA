using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace SICER.COMMON.Dao
{
    public static class CompanyDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bCompanyMethodEnum method, out string requestMethod)
        {
            baseAddress = bCompany.GetUriBaseAddress();
            t = bCompany.GetMethodTemplate(method, out requestMethod);
        }

        public static Company GetCompanyById(int iId, bool bValidateNullResponse = false)
        {
            Company company = null;

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bCompanyMethodEnum.GetCompany, out requestMethod);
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

            company = JsonConvert.DeserializeObject<Company>(tramaJson);

            if (bValidateNullResponse && company == null)
            {
                throw new Exception($"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.");
            }

            return company;
        }

        public static List<Company> GetSICERCompanies()
        {

            var res = new List<Company>();
            try
            {
                //var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var uriBase = "http://localhost:8036";
                var restResponse = new Helpers.HttpClientApiResult<Company, object>()
                   .ResponseDataGet($"{uriBase}/api/Company/List");

                if (restResponse?.IsValid ?? false)
                {
                    res.AddRange(restResponse.EntityList);
                }
            }
            catch (Exception) { }

            return res;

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
            List<Company> companies;

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bCompanyMethodEnum.GetCompaniesByUser, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idUser", IdUser);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            companies = JsonConvert.DeserializeObject<List<Company>>(tramaJson);

            return companies ?? new List<Company>(); ;
        }

        public static Company GetCompanySmtpCredentials(int iId, string key)
        {
            Company smtpCredentials = null;

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bCompanyMethodEnum.GetCompanySmtpCredentials, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", iId.ToString());
            vals.Add("key", key);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            smtpCredentials = JsonConvert.DeserializeObject<Company>(tramaJson);

            if (smtpCredentials == null)
            {
                throw new Exception($"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.");
            }

            return smtpCredentials;
        }

        public static Company GetCompanySAPCredentials(int iId, string key)
        {
            Company sapCredentials = null;

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bCompanyMethodEnum.GetCompanySAPCredentials, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", iId.ToString());
            vals.Add("key", key);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            sapCredentials = JsonConvert.DeserializeObject<Company>(tramaJson);

            if (sapCredentials == null)
            {
                throw new Exception($"El objeto {nameof(Company)} con ID N° {iId} no ha sido identificado.");
            }

            return sapCredentials;
        }
    }
}
