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
    public static class UserAccountDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bUserAccountMethodEnum method, out string requestMethod)
        {

            baseAddress = bUserAccount.GetUriBaseAddress();
            t = bUserAccount.GetMethodTemplate(method, out requestMethod);
        }

        public static UserAccount GetUserAccountById(int iId)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bUserAccountMethodEnum.GetUserAccount, out requestMethod);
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

            var UserAccount = JsonConvert.DeserializeObject<UserAccount>(tramaJson);

            return UserAccount;
        }

        public static List<UserAccount> GetUserAccount(string idUser, string idCompany, string accountCode, string currency)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bUserAccountMethodEnum.GetUserAccounts, out requestMethod);
            //baseAddress = new Uri("");
            vals = new NameValueCollection();
            vals.Add("idUser", idUser);
            vals.Add("idCompany", idCompany);
            vals.Add("accountCode", accountCode);
            vals.Add("currency", currency);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var UserAccounts = JsonConvert.DeserializeObject<List<UserAccount>>(tramaJson);

            return UserAccounts;
        }

    }
}
