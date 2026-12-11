using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.DTOs;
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
    public static class ExpReportDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bExpReportMethodEnum method, out string requestMethod)
        {
            baseAddress = bExpReport.GetUriBaseAddress();
            t = bExpReport.GetMethodTemplate(method, out requestMethod);
        }

        public static ExpReport GetExpReportById(int id, bool bValidateNullResponse = false)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.GetExpReport, out requestMethod);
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

            var obj = JsonConvert.DeserializeObject<ExpReport>(tramaJson);

            if (bValidateNullResponse && obj == null)
            {
                throw new Exception($"El objeto {nameof(ExpReport)} con ID N° {id} no ha sido identificado.");
            }

            return obj;
        }

        public static ExpReport CreateExpReport(ExpReport expReport)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.CreateExpReport, out requestMethod);

            candidate = new Uri($"{baseAddress}expReport");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expReport);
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

            return JsonConvert.DeserializeObject<ExpReport>(tramaJson);
        }

        public static ExpReportWithExpenses CreateExpReportWithExpenses(ExpReportWithExpenses expReport)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.CreateExpReportWithExpenses, out requestMethod);

            candidate = new Uri($"{baseAddress}ExpReport/Transaction");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expReport);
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

            return JsonConvert.DeserializeObject<ExpReportWithExpenses>(tramaJson);
        }

        public static ExpReportWithExpenses UpdateExpReportWithExpenses(ExpReportWithExpenses expReport)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.UpdateExpReportWithExpenses, out requestMethod);

            candidate = new Uri($"{baseAddress.AbsoluteUri}ExpReport/Transaction");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(expReport);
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

            return JsonConvert.DeserializeObject<ExpReportWithExpenses>(tramaJson);
        }

        //[Obsolete("Se requiere utilizar el método UpdateExpReport() que recibe HttpClient como parámetro de entrada.")]
        //public static ExpReport UpdateExpReport(ExpReport expense)
        //{

        //    Uri baseAddress, candidate;
        //    UriTemplate t;
        //    UriTemplateMatch tm;
        //    HttpWebRequest request;
        //    HttpWebResponse response;
        //    StreamReader reader;
        //    string requestMethod, tramaJson;
        //    GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.UpdateExpReport, out requestMethod);

        //    candidate = new Uri($"{baseAddress}expReport");
        //    tm = t.Match(baseAddress, candidate);

        //    string postData = new JavaScriptSerializer().Serialize(expense);
        //    byte[] data = Encoding.UTF8.GetBytes(postData);

        //    request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
        //    request.Method = requestMethod;
        //    request.ContentLength = data.Length;
        //    request.ContentType = "application/json";

        //    request.GetRequestStream().Write(data, 0, data.Length);

        //    response = (HttpWebResponse)request.GetResponse();
        //    reader = new StreamReader(response.GetResponseStream());
        //    tramaJson = reader.ReadToEnd();
        //    reader.Dispose();

        //    return JsonConvert.DeserializeObject<ExpReport>(tramaJson);
        //}

        public static void DeleteExpReport(ExpReport expense)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.DeleteExpReport, out requestMethod);

            candidate = new Uri($"{baseAddress}expReport");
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

        public static List<ExpReport> GetExpReports(int? idCompany = null, int? idPolicy = null, int? idFund = null
            , int? idBPartner = null, int? type = null, string title = "", string reportNbr = "", int? status = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.GetExpReports, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany == null ? string.Empty : idCompany.ToString());
            vals.Add("idPolicy", idPolicy == null ? string.Empty : idPolicy.ToString());
            vals.Add("idFund", idFund == null ? string.Empty : idFund.ToString());
            vals.Add("idBPartner", idBPartner == null ? string.Empty : idBPartner.ToString());
            vals.Add("type", type == null ? string.Empty : type.ToString());
            vals.Add("title", title);
            vals.Add("reportNbr", reportNbr);
            vals.Add("status", status == null ? string.Empty : status.ToString());
            vals.Add("dateFrom", dateFrom == null ? string.Empty : dateFrom.ToString());
            vals.Add("dateTo", dateTo == null ? string.Empty : dateTo.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<List<ExpReport>>(tramaJson);
        }

        public static List<ExpReport> GetPendentsExpReportToSAP(int idCompany)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.GetPendentsExpReportToSAP, out requestMethod);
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

            var result = JsonConvert.DeserializeObject<List<ExpReport>>(tramaJson);
            if (result == null) result = new List<ExpReport>();

            return result;
        }

        public static List<ExpReport> GetCanceledExpReportsToSAP(int idCompany)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bExpReportMethodEnum.GetCanceledExpReportsToSAP, out requestMethod);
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

            var result = JsonConvert.DeserializeObject<List<ExpReport>>(tramaJson);
            if (result == null) result = new List<ExpReport>();

            return result;
        }

        public static ResponseModel<ResponseDTO> UpdateExpReport(ExpReport expense, HttpClient client)
        {
            var json = JsonConvert.SerializeObject(expense);
            var serviceUri = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            
            var url = $"{serviceUri}/api/ExpReport";

            var stringResponse = new ApiHelper().Put(url, json, client);

            ResponseModel<ResponseDTO> response = JsonConvert.DeserializeObject<ResponseModel<ResponseDTO>>(stringResponse);

            if (response != null && response.IsValid == false)
            {
                throw new InvalidOperationException(response.auditResponse?.responseMessage);
            }

            return response;
        }

        public static ResponseModel<ResponseDTO> UpdateExpReport(ExpReport expReport)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            //uriBase = "http://localhost:8060";
            result = new HttpClientApiResult<ResponseDTO, ExpReport>()
                .ResponseDataPut($"{uriBase}/api/ExpReport", expReport);

            if ((result?.IsValid ?? false) == false)
            {
                throw new Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }            

            return result;
        }
    }
}
