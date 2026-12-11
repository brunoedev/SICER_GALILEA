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
    public static class PolicyDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bPolicyMethodEnum method, out string requestMethod)
        {

            baseAddress = bPolicy.GetUriBaseAddress();
            t = bPolicy.GetMethodTemplate(method, out requestMethod);
        }

        public static Policy GetPolicyById(int iId, bool bValidateNullResponse = false)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bPolicyMethodEnum.GetPolicy, out requestMethod);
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

            var obj = JsonConvert.DeserializeObject<Policy>(tramaJson);

            if (bValidateNullResponse && obj == null)
            {
                throw new Exception($"El objeto {nameof(Policy)} con ID N° {iId} no ha sido identificado.");
            }

            return obj;
        }

        public static List<Policy> GetPolicies(string idCompany = "", string type = "", string name = "", byte? isTpFundPolicy = null, byte? hasWorkflow = null, string account = "", string currency = "")
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bPolicyMethodEnum.GetPolicies, out requestMethod);
            vals = new NameValueCollection();
            if (!string.IsNullOrEmpty(idCompany)) vals.Add("idCompany", idCompany);
            if (!string.IsNullOrEmpty(type)) vals.Add("type", type);
            if (!string.IsNullOrEmpty(name)) vals.Add("name", name);
            if (!(isTpFundPolicy == null)) vals.Add("isTpFundPolicy", isTpFundPolicy.ToString());
            if (!(hasWorkflow == null)) vals.Add("hasWorkflow", hasWorkflow.ToString());
            if (!string.IsNullOrEmpty(account)) vals.Add("account", account);
            if (!string.IsNullOrEmpty(currency)) vals.Add("currency", currency);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var responseDeser = JsonConvert.DeserializeObject<List<Policy>>(tramaJson);

            return responseDeser;
        }
    }
}
