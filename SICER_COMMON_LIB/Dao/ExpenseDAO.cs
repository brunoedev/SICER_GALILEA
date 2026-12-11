using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.COMMON.Dao
{
    public static class ExpenseDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bExpenseMethodEnum method, out string requestMethod)
        {
            baseAddress = bExpense.GetUriBaseAddress();
            t = bExpense.GetMethodTemplate(method, out requestMethod);
        }

        public static Expense GetExpenseById(int id, bool bValidateNullResponse = false)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.GetExpense, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", id.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            //var expense =  JsonConvert.DeserializeObject<Expense>(tramaJson);
            var expense = JsonConvert.DeserializeObject<Expense>(tramaJson);

            if (bValidateNullResponse && expense == null)
            {
                throw new Exception($"El objeto {nameof(Expense)} con ID N° {id} no ha sido identificado.");
            }

            return expense;
        }

        public static List<Expense> GetExpenses(string idCompany = "", string idPolicy = "", string idExpReport = "", string idFundRefund = "", string idBPartner = ""
            , string idUser = "", string docType = "", string docSubType = "", string status = "", string dateFrom = "", string dateTo = "")
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.GetExpenses, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany);
            vals.Add("idPolicy", idPolicy);
            vals.Add("idExpReport", idExpReport);
            vals.Add("idFundRefund", idFundRefund);
            vals.Add("idBPartner", idBPartner);
            vals.Add("idUser", idUser);
            vals.Add("docType", docType);
            vals.Add("docSubType", docSubType);
            vals.Add("status", status);
            vals.Add("dateFrom", dateFrom);
            vals.Add("dateTo", dateTo);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<List<Expense>>(tramaJson);
        }

        public static List<Expense> GetExpensesById(List<int> expensesId)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.GetExpensesById, out requestMethod);

            candidate = new Uri($"{baseAddress}Expense/ListById");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expensesId);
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

            return JsonConvert.DeserializeObject<List<Expense>>(tramaJson);
        }

        public static Expense CreateExpense(Expense expense)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.CreateExpense, out requestMethod);

            candidate = new Uri($"{baseAddress}expense");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expense);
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

            return JsonConvert.DeserializeObject<Expense>(tramaJson);
        }

        public static Expense UpdateExpense(Expense expense)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.UpdateExpense, out requestMethod);

            candidate = new Uri($"{baseAddress}expense");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expense);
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

            return JsonConvert.DeserializeObject<Expense>(tramaJson);
        }

        public static void DeleteExpense(Expense expense)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.DeleteExpense, out requestMethod);

            candidate = new Uri($"{baseAddress}expense");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expense);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.Headers.Set("Pragma", "no-cache");
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }

        public static List<Expense> GetExpensesByIdExpReport(int idExpReport/*, int? Status*/)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.GetExpenses, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idExpReport", idExpReport.ToString());
            //vals.Add("status", Status.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var expenses = JsonConvert.DeserializeObject<List<Expense>>(tramaJson);

            if (expenses == null) expenses = new List<Expense>();

            return expenses;
        }

        public static List<Expense> GetPendentsExpenseToSAP(int idCompany, int IdExpReport)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.GetPendentsExpenseToSAP, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany.ToString());
            vals.Add("IdExpReport", IdExpReport.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            //var result = JsonConvert.DeserializeObject<List<Expense>>(tramaJson);
            var result = JsonConvert.DeserializeObject<List<Expense>>(tramaJson);
            if (result == null) result = new List<Expense>();

            return result;
        }

        public static List<Expense> GetCanceledExpensesToSAP(int idCompany)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.GetCanceledExpensesToSAP, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var result = JsonConvert.DeserializeObject<List<Expense>>(tramaJson);
            if (result == null) result = new List<Expense>();

            return result;
        }
    }
}
