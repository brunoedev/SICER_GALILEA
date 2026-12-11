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
    public static class UserAccountDAO
    {
        //public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bUserAccountMethodEnum method, out string requestMethod)
        //{

        //    baseAddress = bUserAccount.GetUriBaseAddress();
        //    t = bUserAccount.GetMethodTemplate(method, out requestMethod);
        //}

        public static UserAccount GetUserAccountById(int iId)
        {

            UserAccount userAccount = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<UserAccount, object>()
                    .ResponseDataGet($"{uriBase}/api/UserAccount/{iId}");

                if (response.IsValid)
                {
                    userAccount = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (userAccount == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(UserAccount)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(UserAccount)} con ID N° {iId} no ha sido identificado.");
            }

            return userAccount;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bUserAccountMethodEnum.GetUserAccount, out requestMethod);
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

            //var UserAccount = JsonConvert.DeserializeObject<UserAccount>(tramaJson);

            //return UserAccount;
        }

        public static List<UserAccount> GetUserAccount(string idUser, string idCompany, string accountCode, string currency)
        {

            List<UserAccount> userAccount = new List<UserAccount>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<UserAccount, object>()
                   .ResponseDataGet($"{uriBase}/api/UserAccount/Search?IdUser={idUser}&IdCompany={idCompany}&AccountCode={accountCode}&Currency={currency}");

                if (response.IsValid)
                {
                    userAccount.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            return userAccount;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bUserAccountMethodEnum.GetUserAccounts, out requestMethod);
            ////baseAddress = new Uri("");
            //vals = new NameValueCollection();
            //vals.Add("idUser", idUser);
            //vals.Add("idCompany", idCompany);
            //vals.Add("accountCode", accountCode);
            //vals.Add("currency", currency);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var UserAccounts = JsonConvert.DeserializeObject<List<UserAccount>>(tramaJson);

            //return UserAccounts;
        }

    }
}
