using Newtonsoft.Json;
using SICER.EXT.TOSCR.Herramientas;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.DTOs;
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
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Dao
{
    public static class TpFundDAO
    {
        
        public static TpFund GetTpFundById(int iId, bool bValidateNullResponse = false)
        {
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.GetTpFund, out requestMethod);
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

            //var tpFund = JsonConvert.DeserializeObject<TpFund>(tramaJson);
            TpFund tpFund = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<TpFund, object>()
                    .ResponseDataGet($"{uriBase}/api/TpFund/{iId}");

                if (response.IsValid)
                {
                    tpFund = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (bValidateNullResponse && tpFund == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(TpFund)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(TpFund)} con ID N° {iId} no ha sido identificado.");
            }

            return tpFund;
        }

        public static TpFund CreateTpFund(TpFund tpFund)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, TpFund>()
                                        .ResponseDataPost($"{uriBase}/api/TpFund", tpFund);

            tpFund.Id = result.Entity.Id;

            if ((result?.IsValid ?? false) == false)
            {
                tpFund = new TpFund();

                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor",

                     }, HttpStatusCode.InternalServerError);
            }

            return tpFund;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.CreateTpFund, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFund);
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

            //return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> UpdateTpFund(TpFund tpFund)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, TpFund>()
                .ResponseDataPut($"{uriBase}/api/TpFund", tpFund);

            if ((result?.IsValid ?? false) == false)
            {


                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return result;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.UpdateTpFund, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFund);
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

            //return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }

        public static void DeleteTpFund(TpFund tpFund)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var deltpFund = new DeleteModel()
            {
                id = tpFund.Id,
                idUpdUser = tpFund.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}/api/TpFund", deltpFund);

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.DeleteTpFund, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFund);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }

        public static List<TpFund> GetTpFunds(string idCompany = "", string idPolicy = "", string tpFundCode = "",
                                                     string tpFundName = "", string idBPartner = "", string orderCode = "")
        {

            List<TpFund> tpFunds = new List<TpFund>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<TpFund, object>()
                   .ResponseDataGet($"{uriBase}/api/TpFund/Search?IdCompany={idCompany}&IdPolicy={idPolicy}&TpFundCode={tpFundCode}&TpFundName={tpFundName}&IdBPartner={idBPartner}&OrderCode={orderCode}");

                if (response.IsValid)
                {
                    tpFunds.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            return tpFunds;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.GetTpFunds, out requestMethod);
            //vals = new NameValueCollection();
            //if (!string.IsNullOrEmpty(idCompany)) vals.Add("idCompany", idCompany);
            //if (!string.IsNullOrEmpty(idPolicy)) vals.Add("idPolicy", idPolicy);
            //if (!string.IsNullOrEmpty(tpFundCode)) vals.Add("tpFundCode", tpFundCode);
            //if (!string.IsNullOrEmpty(tpFundName)) vals.Add("tpFundName", tpFundName);
            //if (!string.IsNullOrEmpty(idBPartner)) vals.Add("idBPartner", idBPartner);
            //if (!string.IsNullOrEmpty(orderCode)) vals.Add("orderCode", orderCode);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var tpFundList = JsonConvert.DeserializeObject<List<TpFund>>(tramaJson);

            //return tpFundList;
        }

        public static ResponseModel<ResponseDTO> CommitTpBalance(TpFundGetCommitTpBalanceModel tpFund)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataPut($"{uriBase}/api/TpFund/CommitTpBalance", tpFund);

            if ((result?.IsValid ?? false) == false)
            {

                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return result;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, oFundMethodEnum.CommitTpBalance, out requestMethod);
            //vals = new NameValueCollection();
            //if (!string.IsNullOrEmpty(id)) vals.Add("id", id);
            //if (!string.IsNullOrEmpty(commitBalance)) vals.Add("commitBalance", commitBalance);
            //if (!string.IsNullOrEmpty(currCode)) vals.Add("currCode", currCode);
            //if (!string.IsNullOrEmpty(exchangeRate)) vals.Add("exchangeRate", exchangeRate);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(new TpFund());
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

            //return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }
        public static ResponseModel<ResponseDTO> UncommitTpBalance(TpFundGetCommitTpBalanceModel tpFund)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataPut($"{uriBase}/api/TpFund/UncommitTpBalance", tpFund);

            if ((result?.IsValid ?? false) == false)
            {

                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return result;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, oFundMethodEnum.UncommitTpBalance, out requestMethod);
            //vals = new NameValueCollection();
            //if (!string.IsNullOrEmpty(id)) vals.Add("id", id);
            //if (!string.IsNullOrEmpty(commitBalance)) vals.Add("commitBalance", commitBalance);
            //if (!string.IsNullOrEmpty(currCode)) vals.Add("currCode", currCode);
            //if (!string.IsNullOrEmpty(exchangeRate)) vals.Add("exchangeRate", exchangeRate);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(new TpFund());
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

            //return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }

       
    }
}
