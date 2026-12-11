using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.Extensions;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Dao
{
    public static class UserAccountDAO
    {
        public static void GetUriTemp(out JavaScriptSerializer js, out Uri baseAddress, out UriTemplate t, bUserAccountMethodEnum method, out string requestMethod)
        {
            js = new JavaScriptSerializer();
            baseAddress = bUserAccount.GetUriBaseAddress();
            t = bUserAccount.GetMethodTemplate(method, out requestMethod);
        }

        internal static UserAccount GetUserAccountById(int iId)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out js, out baseAddress, out t, bUserAccountMethodEnum.GetUserAccount, out requestMethod);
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

            var UserAccount = js.Deserialize<UserAccount>(tramaJson);

            return UserAccount;
        }

        internal static List<UserAccount> GetUserAccount(string idUser, string idCompany, string accountCode, string currency)
        {
            JavaScriptSerializer js;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out js, out baseAddress, out t, bUserAccountMethodEnum.GetUserAccounts, out requestMethod);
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

            var UserAccounts = js.Deserialize<List<UserAccount>>(tramaJson);

            return UserAccounts;
        }

    }
}
