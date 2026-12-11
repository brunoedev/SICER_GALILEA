using Newtonsoft.Json;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.DTOs;
using SICER.EXT.TOSCR.Libreria.Enums.UriColl;
using SICER.EXT.TOSCR.Libreria.Exception;
using SICER.EXT.TOSCR.Libreria.Helpers;

using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Net;
using System.ServiceModel.Web;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Dao
{
    public static class FundRefundDAO
    {
        //public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bFundRefundMethodEnum method, out string requestMethod)
        //{
        //    baseAddress = bFundRefund.GetUriBaseAddress();
        //    t = bFundRefund.GetMethodTemplate(method, out requestMethod);
        //}

        //public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, oFundMethodEnum method, out string requestMethod)
        //{
        //    baseAddress = oFunds.GetUriBaseAddress();
        //    t = oFunds.GetMethodTemplate(method, out requestMethod);
        //}

        public static FundRefund GetFundRefundById(int id, bool bValidateNullResponse = false)
        {

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bFundRefundMethodEnum.GetFundRefund, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("id", id.ToString());

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var obj = JsonConvert.DeserializeObject<FundRefund>(tramaJson);
            FundRefund obj = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<FundRefund, object>()
                    .ResponseDataGet($"{uriBase}/api/FundRefund/{id}");

                if (response.IsValid)
                {
                    obj = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (bValidateNullResponse && obj == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(FundRefund)} con ID N° {id} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);
                //throw new Exception($"El objeto {nameof(FundRefund)} con ID N° {id} no ha sido identificado.");
            }

            return obj;
        }

        public static ResponseModel<ResponseDTO> CreateFundRefund(FundRefund fundRefund)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, FundRefund>()
                                        .ResponseDataPost($"{uriBase}/api/FundRefund", fundRefund);

            if ((result?.IsValid ?? false) == false)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                //        result.auditResponse?.responseMessage :
                //        "No se pudo establecer conexión con el servidor");
            }

            return result;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //GetUriTemp(out baseAddress, out t, bFundRefundMethodEnum.CreateFundRefund, out requestMethod);

            //candidate = new Uri($"{baseAddress}fundRefund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundRefund);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<FundRefund>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> CreateFundRefundWithExpenses(FundRefundWithExpenses fundRefund)
        {
            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, FundRefund>()
                                        .ResponseDataPost($"{uriBase}/api/FundRefund", fundRefund);

            if ((result?.IsValid ?? false) == false)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                //        result.auditResponse?.responseMessage :
                //        "No se pudo establecer conexión con el servidor");
            }

            return result;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //GetUriTemp(out baseAddress, out t, bFundRefundMethodEnum.CreateFundRefundWithExpenses, out requestMethod);

            //candidate = new Uri($"{baseAddress}FundRefund/Transaction");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundRefund);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<FundRefundWithExpenses>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> UpdateFundRefund(FundRefund fundRefund)
        {
            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, FundRefund>()
                                        .ResponseDataPut($"{uriBase}/api/FundRefund", fundRefund);

            if ((result?.IsValid ?? false) == false)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                //        result.auditResponse?.responseMessage :
                //        "No se pudo establecer conexión con el servidor");
            }

            return result;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //GetUriTemp(out baseAddress, out t, bFundRefundMethodEnum.UpdateFundRefund, out requestMethod);

            //candidate = new Uri($"{baseAddress}fundRefund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundRefund);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";

            //request.GetRequestStream().Write(data, 0, data.Length);

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<FundRefund>(tramaJson);
        }

        public static void DeleteFundRefund(FundRefund fundRefund)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var delfrefund = new DeleteModel()
            {
                id = fundRefund.Id,
                idUpdUser = fundRefund.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}​/api​/FundRefund", delfrefund);

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bFundRefundMethodEnum.DeleteFundRefund, out requestMethod);

            //candidate = new Uri($"{baseAddress}fundRefund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundRefund);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }


        //[Obsolete("This method is obsolete. Call Execute instead.", true)]
        //public static FundRefund ExecuteFundRefund(FundRefund fundRefund)
        //{
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //GetUriTemp(out baseAddress, out t, oFundMethodEnum.ExecuteFundRefund, out requestMethod);

            //candidate = new Uri($"{baseAddress}FundRefund/Execute");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundRefund);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";

            //request.GetRequestStream().Write(data, 0, data.Length);

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<FundRefund>(tramaJson);
        //}

        /************************************************************************************************************************/

        public static FundRefund Execute(FundRefund fundRefund)
        {
            var fondo = JsonConvert.SerializeObject(fundRefund);

            ResponseModel <ResponseDTO> result;
            ResponseModel<FundRefund> response;
            int id;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            //uriBase = "http://localhost:8060";
            result = new HttpClientApiResult<ResponseDTO, FundRefund>()
                .ResponseDataPost($"{uriBase}/api/FundRefund/execute", fundRefund);

            if (result.IsValid == false)
            {
                //throw new WebFaultException<FundException>(
                //     new FundException()
                //     {
                //         Codigo = "-9999",
                //         Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                //        result.auditResponse?.responseMessage :
                //        "No se pudo establecer conexión con el servidor",

                //     }, HttpStatusCode.InternalServerError);

                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }
            else
            {
                id = result.Entity.Id;
                response = new HttpClientApiResult<FundRefund, FundRefund>()
                            .ResponseDataGet($"{uriBase}/api/FundRefund/{id}");
            }

            return response?.Entity;
        }
    }
}
