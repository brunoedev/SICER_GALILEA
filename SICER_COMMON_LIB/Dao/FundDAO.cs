using log4net;
using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.Helpers;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.COMMON.Dao
{
    public static class FundDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bFundMethodEnum method, out string requestMethod)
        {

            baseAddress = bFunds.GetUriBaseAddress();
            t = bFunds.GetMethodTemplate(method, out requestMethod);
        }

        public static Fund GetFundById(int iId, bool bValidateNullResponse = false)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bFundMethodEnum.GetFund, out requestMethod);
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

            var fund = JsonConvert.DeserializeObject<Fund>(tramaJson);

            if (bValidateNullResponse && fund == null)
            {
                throw new Exception($"El objeto {nameof(Fund)} con ID N° {iId} no ha sido identificado.");
            }

            return fund;
        }

        public static List<Fund> GetFundByCode(string idCompany, string fundCode)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bFundMethodEnum.GetFunds, out requestMethod);
            //baseAddress = new Uri("");
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany);
            vals.Add("fundCode", fundCode);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var funds = JsonConvert.DeserializeObject<List<Fund>>(tramaJson);

            return funds;
        }

        public static Fund CreateFund(Fund fund)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bFundMethodEnum.CreateFund, out requestMethod);

            candidate = new Uri($"{baseAddress}fund");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fund);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<Fund>(tramaJson);
        }

        public static Fund UpdateFund(Fund fund)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bFundMethodEnum.UpdateFund, out requestMethod);

            candidate = new Uri($"{baseAddress}fund");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fund);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.ContentLength = data.Length;
            request.ContentType = "application/json";

            request.GetRequestStream().Write(data, 0, data.Length);

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<Fund>(tramaJson);
        }

        [Obsolete("Se requiere utilizar el método DeleteFund() que recibe HttpClient como parámetro de entrada.", true)]
        public static void DeleteFund(Fund fund)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bFundMethodEnum.DeleteFund, out requestMethod);

            candidate = new Uri($"{baseAddress}Fund");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(fund);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.Headers.Set("Pragma", "no-cache");
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }

        public static void DeleteFund(Fund fund, HttpClient client)
        {
            var json = JsonConvert.SerializeObject(fund);
            var serviceUri = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            var url = $"{serviceUri}/api/Fund";
           
            new ApiHelper().Delete(url, json, client);
        }
    }
}
