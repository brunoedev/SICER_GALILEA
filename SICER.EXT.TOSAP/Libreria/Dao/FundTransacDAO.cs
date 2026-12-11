using Newtonsoft.Json;
using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.DTOs;
using SICER.EXT.TOSAP.Libreria.Exception;
using SICER.EXT.TOSAP.Libreria.Helpers;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.ServiceModel.Web;

namespace SICER.EXT.TOSAP.Libreria.Dao
{
    public static class FundTransacDAO
    {
        //public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, oFundMethodEnum method, out string requestMethod)
        //{

        //    baseAddress = oFunds.GetUriBaseAddress();
        //    t = oFunds.GetMethodTemplate(method, out requestMethod);
        //}

        //public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bFundTransacMethodEnum method, out string requestMethod)
        //{

        //    baseAddress = bFundTransac.GetUriBaseAddress();
        //    t = bFundTransac.GetMethodTemplate(method, out requestMethod);
        //}

        [Obsolete("This method is obsolete. Call Registrer instead.", true)]
        public static ResponseModel<ResponseDTO> RegistrerFundTransac(FundTransac fundTransac)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, FundTransac>()
                                        .ResponseDataPost($"{uriBase}/api/FundTransac", fundTransac);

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

            ////Uri baseAddress, candidate;
            ////UriTemplate t;
            ////UriTemplateMatch tm;
            ////HttpWebRequest request;
            ////HttpWebResponse response;
            ////StreamReader reader;
            ////string requestMethod, tramaJson;

            ////GetUriTemp(out baseAddress, out t, oFundMethodEnum.RegistrerFundTransac, out requestMethod);
            ////candidate = new Uri($"{baseAddress}fund/transac");
            ////tm = t.Match(baseAddress, candidate);

            ////string postData = new JavaScriptSerializer().Serialize(fundTransac);
            ////byte[] data = Encoding.UTF8.GetBytes(postData);

            ////request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            ////request.Method = requestMethod;
            ////request.ContentLength = data.Length;
            ////request.ContentType = "application/json";
            ////request.GetRequestStream().Write(data, 0, data.Length);

            ////response = (HttpWebResponse)request.GetResponse();
            ////reader = new StreamReader(response.GetResponseStream());
            ////tramaJson = reader.ReadToEnd();
            ////reader.Dispose();

            ////return JsonConvert.DeserializeObject<FundTransac>(tramaJson);

        }

        public static List<FundTransac> GetFundTransactions(string id = null, string idCompany = null, string idFund = null, string transType = null, string fundCurr = null, string operationCode = null)
        {

            List<FundTransac> fundTransac = new List<FundTransac>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {

                //var response = new HttpClientApiResult<FundTransac, object>()
                //   .ResponseDataGet($"{uriBase}/api/FundTransac/Search?IdFundTransac={id}&IdCompany={idCompany}&IdFund={idFund}&TransType={transType}&FundCurr={fundCurr}&OperationCode={operationCode}");
                var response = new HttpClientApiResult<FundTransac, object>()
                   .ResponseDataGet($"{uriBase}/api/FundTransac/Search?IdFund={idFund}&TransType={transType}");

                if (response.IsValid)
                {
                    if (response.EntityList != null)
                    {
                        fundTransac.AddRange(response.EntityList);
                    }
                    else
                    {
                        fundTransac.Add(response.Entity);
                    }

                }
            }
            catch (System.Exception ex) { }

            if (fundTransac == null) fundTransac = new List<FundTransac>();

            return fundTransac;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.GetFundTransactions, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("id", id);
            //vals.Add("idCompany", idCompany);
            //vals.Add("idFund", idFund);
            //vals.Add("transType", transType);
            //vals.Add("fundCurr", fundCurr);
            //vals.Add("operationCode", operationCode);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<List<FundTransac>>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> CreateFundTransac(FundTransac fundTransac)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            fundTransac.TransDate = fundTransac.TransDate.Date; //Eliminamos las horas de la fecha de transacción
            fundTransac.TransAccDate = fundTransac.TransAccDate.Date; //Eliminamos las horas de la fecha de transacción

            result = new HttpClientApiResult<ResponseDTO, FundTransac>()
                                        .ResponseDataPost($"{uriBase}/api/FundTransac", fundTransac);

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

            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.CreateFundTransac, out requestMethod);
            //candidate = new Uri($"{baseAddress}fundTransac");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundTransac);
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

            //return JsonConvert.DeserializeObject<FundTransac>(tramaJson);

        }


        public static FundTransac UpdateFundTransac(FundTransac fundTransac)
        {
            var fondo = JsonConvert.SerializeObject(fundTransac);

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            fundTransac.TransDate = fundTransac.TransDate.Date; //Eliminamos las horas de la fecha de transacción
            fundTransac.TransAccDate = fundTransac.TransAccDate.Date; //Eliminamos las horas de la fecha de transacción

            result = new HttpClientApiResult<ResponseDTO, FundTransac>()
                                        .ResponseDataPut($"{uriBase}/api/FundTransac", fundTransac);

            if ((result?.IsValid ?? false) == false)
            {
                fundTransac = new FundTransac();

                //throw new WebFaultException<FundException>(
                //    new FundException()
                //    {
                //        Codigo = "-9999",
                //        Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                //        result.auditResponse?.responseMessage :
                //        "No se pudo establecer conexión con el servidor",

                //    }, HttpStatusCode.InternalServerError);

                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return fundTransac;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;

            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.UpdateFundTransac, out requestMethod);
            //candidate = new Uri($"{baseAddress}FundTransac");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundTransac);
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

            //return JsonConvert.DeserializeObject<FundTransac>(tramaJson);
        }


        public static void DeleteFundTransac(FundTransac fundTransac)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var delFund = new DeleteModel()
            {
                id = fundTransac.Id,
                idUpdUser = fundTransac.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}​/api​/FundTransac", delFund);

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.DeleteFundTransac, out requestMethod);

            //candidate = new Uri($"{baseAddress}FundTransac");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundTransac);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }

        public static List<FundTransac> GetPendentsFundTransactions(int iIdCompany)
        {

            List<FundTransac> fundTransac = new List<FundTransac>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<FundTransac, object>()
                   .ResponseDataGet($"{uriBase}/api/FundTransac/GetPendingFundTransacs?IdCompany={iIdCompany}");

                if (response.EntityList != null)
                {
                    fundTransac.AddRange(response.EntityList);
                }
                else
                {
                    fundTransac.Add(response.Entity);
                }
            }
            catch (System.Exception ex) { }

            if (fundTransac == null) fundTransac = new List<FundTransac>();

            return fundTransac;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.GetPendentsFundTransactions, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("idCompany", iIdCompany.ToString());

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<List<FundTransac>>(tramaJson);
        }

        public static List<FundTransacDet> GetFundTransacDetails(
            string idFundTransac = "", string integrationType = "", string integrationCode = "", string idExpense = "", string idExpReport = "")
        {

            List<FundTransacDet> fundTransac = new List<FundTransacDet>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<FundTransacDet, object>()
                   .ResponseDataGet($"{uriBase}/api/FundTransac/GetFundTransacsDetails?IdFundTransac={idFundTransac}&IntegrationType={integrationType}&IntegrationCode={integrationCode}&IdExpense={idExpense}&IdExpReport={idExpReport}");

                if (response.IsValid)
                {
                    if (response.EntityList != null)
                    {
                        fundTransac.AddRange(response.EntityList);
                    }
                    else
                    {
                        fundTransac.Add(response.Entity);
                    }

                }
            }
            catch (System.Exception ex) { }

            if (fundTransac == null) fundTransac = new List<FundTransacDet>();

            return fundTransac;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.GetFundTransacDetails, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("idFundTransac", idFundTransac);
            //vals.Add("integrationType", integrationType);
            //vals.Add("integrationCode", integrationCode);
            //vals.Add("idExpense", idExpense);
            //vals.Add("idExpReport", idExpReport);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<List<FundTransacDet>>(tramaJson);
        }

        public static FundTransacDet CreateFundTransacDet(FundTransacDet tDet)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, FundTransacDet>()
                                        .ResponseDataPost($"{uriBase}/api/FundTransacDet", tDet);

            if ((result?.IsValid ?? false) == false)
            {
                tDet = new FundTransacDet();

                //throw new WebFaultException<FundException>(
                //    new FundException()
                //    {
                //        Codigo = "-9999",
                //        Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                //        result.auditResponse?.responseMessage :
                //        "No se pudo establecer conexión con el servidor",

                //    }, HttpStatusCode.InternalServerError);

                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }
            else
            {
                tDet.Id = result.Entity.Id;
            }

            return tDet;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;

            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.CreateFundTransacDet, out requestMethod);
            //candidate = new Uri($"{baseAddress}FundTransacDet");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tDet);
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

            //return JsonConvert.DeserializeObject<FundTransacDet>(tramaJson);

        }

        public static ResponseModel<ResponseDTO> UpdateFundTransacDet(FundTransacDet tDet)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, FundTransacDet>()
                                        .ResponseDataPut($"{uriBase}/api/FundTransacDet", tDet);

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

            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.UpdateFundTransacDet, out requestMethod);
            //candidate = new Uri($"{baseAddress}FundTransacDet");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tDet);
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

            //return JsonConvert.DeserializeObject<FundTransacDet>(tramaJson);
        }

        public static void DeleteFundTransacDet(FundTransacDet tDet)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var delFund = new DeleteModel()
            {
                id = tDet.Id,
                idUpdUser = tDet.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}​/api​/FundTransacDet", delFund);

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.DeleteFundTransacDet, out requestMethod);

            //candidate = new Uri($"{baseAddress}FundTransacDet");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tDet);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }

        public static List<FundTransac> GetCanceledFundTransac(int idCompany, string idFund = "", string transSubTypeExcluded = "")
        {

            List<FundTransac> fundTransac = new List<FundTransac>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<FundTransac, object>()
                   .ResponseDataGet($"{uriBase}/api/FundTransac/GetFundTransacsCanceledSAP?IdCompany={idCompany}&IdFund={idFund}&TransSubTypeExcluded={transSubTypeExcluded}");

                if (response.IsValid)
                {
                    if (response.EntityList != null)
                    {
                        fundTransac.AddRange(response.EntityList);
                    }
                    else
                    {
                        fundTransac.Add(response.Entity);
                    }

                }
            }
            catch (System.Exception ex) { }

            if (fundTransac == null) fundTransac = new List<FundTransac>();

            return fundTransac;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bFundTransacMethodEnum.GetCanceledFundTransac, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("idCompany", idCompany.ToString());
            //vals.Add("idFund", idFund);
            //vals.Add("transSubTypeExcluded", transSubTypeExcluded);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var result = JsonConvert.DeserializeObject<List<FundTransac>>(tramaJson);
            //if (result == null) result = new List<FundTransac>();

            //return result;
        }


        /************************************************************************************************************************/

        public static FundTransac Registrer(FundTransac fundTransac)
        {
            var data = JsonConvert.SerializeObject(fundTransac);
            ResponseModel<ResponseDTO> result;
            ResponseModel<FundTransac> response;
            int id;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            //uriBase = "http://localhost:8030";
            fundTransac.TransDate = fundTransac.TransDate.Date; //Eliminamos las horas de la fecha de transacción
            fundTransac.TransAccDate = fundTransac.TransAccDate.Date; //Eliminamos las horas de la fecha de transacción

            result = new HttpClientApiResult<ResponseDTO, FundTransac>()
                .ResponseDataPost($"{uriBase}/api/FundTransac", fundTransac);

            if ((result?.IsValid ?? false) == false)
            {

                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }
            else
            {
                id = result.Entity.Id;
                response = new HttpClientApiResult<FundTransac, FundTransac>()
                            .ResponseDataGet($"{uriBase}/api/FundTransac/{id}");
            }

            return response?.Entity;
        }
    }
}
