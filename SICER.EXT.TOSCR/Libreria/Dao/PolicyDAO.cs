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
    public static class PolicyDAO
    {


        public static Policy GetPolicyById(int iId, bool bValidateNullResponse = false)
        {

            Policy policy = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<Policy, object>()
                    .ResponseDataGet($"{uriBase}/api/Policy/{iId}");

                if (response.IsValid)
                {
                    policy = response.Entity;
                }
            }
            catch (System.Exception ex) { }


            if (bValidateNullResponse && policy == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(Policy)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(Policy)} con ID N° {iId} no ha sido identificado.");
            }

            return policy;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bPolicyMethodEnum.GetPolicy, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("id", iId.ToString());

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var obj = JsonConvert.DeserializeObject<Policy>(tramaJson);

            //if (bValidateNullResponse && obj == null)
            //{
            //    throw new Exception($"El objeto {nameof(Policy)} con ID N° {iId} no ha sido identificado.");
            //}

            //return obj;
        }

        public static List<Policy> GetPolicies(string idCompany = "", string type = "", string name = "", byte? isTpFundPolicy = null, byte? hasWorkflow = null, string account = "", string currency = "")
        {

            var res = new List<Policy>();
            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

                var restResponse = new Helpers.HttpClientApiResult<Policy, object>()
                   .ResponseDataGet($"{uriBase}/api/Policy/Search?IdCompany={idCompany}&Type={type}&Name={name}&IsTpFundPolicy={isTpFundPolicy}&HasWorkflow={hasWorkflow}&AcctCode={account}&Currency={currency}");

                if (restResponse?.IsValid ?? false)
                {
                    res.AddRange(restResponse.EntityList);
                }
            }
            catch (System.Exception ex) { }

            return res ?? new List<Policy>(); ;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bPolicyMethodEnum.GetPolicies, out requestMethod);
            //vals = new NameValueCollection();
            //if (!string.IsNullOrEmpty(idCompany)) vals.Add("idCompany", idCompany);
            //if (!string.IsNullOrEmpty(type)) vals.Add("type", type);
            //if (!string.IsNullOrEmpty(name)) vals.Add("name", name);
            //if (!(isTpFundPolicy == null)) vals.Add("isTpFundPolicy", isTpFundPolicy.ToString());
            //if (!(hasWorkflow == null)) vals.Add("hasWorkflow", hasWorkflow.ToString());
            //if (!string.IsNullOrEmpty(account)) vals.Add("account", account);
            //if (!string.IsNullOrEmpty(currency)) vals.Add("currency", currency);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var responseDeser = JsonConvert.DeserializeObject<List<Policy>>(tramaJson);

            //return responseDeser;
        }
    }
}
