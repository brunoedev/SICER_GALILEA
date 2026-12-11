using log4net;
using Newtonsoft.Json;
using SICER.EXT.TONOTICE.Libreria.Domains;
using SICER.EXT.TONOTICE.Libreria.DTOs;
using SICER.EXT.TONOTICE.Libreria.Exception;
using SICER.EXT.TONOTICE.Libreria.Helpers;
using SICER.EXT.TONOTICE.Libreria.Models;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.ServiceModel.Web;
using System.Text;

namespace SICER.EXT.TONOTICE.Libreria.Dao
{
    public static class FundDAO
    {

        public static Fund GetFundById(int iId, bool bValidateNullResponse = false)
        {

            Fund fund = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<Fund, object>()
                    .ResponseDataGet($"{uriBase}/api/Fund/{iId}");

                if (response.IsValid)
                {
                    fund = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (bValidateNullResponse && fund == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(Fund)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);
                //throw new Exception($"El objeto {nameof(Fund)} con ID N° {iId} no ha sido identificado.");
            }

            return fund;
        }

        public static List<Fund> GetFundByCode(string idCompany, string fundCode)
        {
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bFundMethodEnum.GetFunds, out requestMethod);
            ////baseAddress = new Uri("");
            //vals = new NameValueCollection();
            //vals.Add("idCompany", idCompany);
            //vals.Add("fundCode", fundCode);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var funds = JsonConvert.DeserializeObject<List<Fund>>(tramaJson);
            List<Fund> funds = new List<Fund>();

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<Fund, object>()
                   .ResponseDataGet($"{uriBase}/api/Fund/Search2?IdCompany={idCompany}&FundCode={fundCode}");

                if (response.IsValid)
                {
                    funds.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }

            if (funds == null) funds = new List<Fund>();

            return funds;
        }

        public static ResponseModel<ResponseDTO> CreateFund(Fund fund)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, Fund>()
                                        .ResponseDataPost($"{uriBase}/api/Fund", fund);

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
            //GetUriTemp(out baseAddress, out t, bFundMethodEnum.CreateFund, out requestMethod);

            //candidate = new Uri($"{baseAddress}fund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fund);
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

            //return JsonConvert.DeserializeObject<Fund>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> UpdateFund(Fund fund)
        {
            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, Fund>()
                                        .ResponseDataPut($"{uriBase}/api/Fund", fund);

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
            //GetUriTemp(out baseAddress, out t, bFundMethodEnum.UpdateFund, out requestMethod);

            //candidate = new Uri($"{baseAddress}fund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fund);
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

            //return JsonConvert.DeserializeObject<Fund>(tramaJson);
        }

        [Obsolete("Se requiere utilizar el método DeleteFund() que recibe HttpClient como parámetro de entrada.", true)]
        public static void DeleteFund(Fund fund)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var delFund = new DeleteModel()
            {
                id = fund.Id,
                idUpdUser = fund.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}/api/Fund", delFund);
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bFundMethodEnum.DeleteFund, out requestMethod);

            //candidate = new Uri($"{baseAddress}Fund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fund);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }

        public static void DeleteFund(Fund fund, HttpClient client)
        {
            var json = JsonConvert.SerializeObject(fund);
            var serviceUri = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            var url = $"{serviceUri}/api/Fund";
           
            new ApiHelper().Delete(url, json, client);
        }

        public static List<Fund> Search2(int idCompany, int? idFund = null, string fundName = null, string fundCode = null, int? fundType = null, int? notFundType = null,
                                         int? status = null, int? idOwnUser = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var res = new List<Fund>();
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var mParams = new List<ParamModel>();
                mParams.Add(new ParamModel("idcompany", idCompany.ToString()));
                if (idFund.HasValue) mParams.Add(new ParamModel("idFund", idFund.Value.ToString()));
                if (!string.IsNullOrEmpty(fundName)) mParams.Add(new ParamModel("fundName", fundName));
                if (!string.IsNullOrEmpty(fundCode)) mParams.Add(new ParamModel("fundCode", fundCode));
                if (fundType.HasValue) mParams.Add(new ParamModel("FundType", fundType.Value.ToString()));
                if (notFundType.HasValue) mParams.Add(new ParamModel("notFundType", notFundType.Value.ToString()));
                if (status.HasValue) mParams.Add(new ParamModel("Status", status.Value.ToString()));
                if (idOwnUser.HasValue) mParams.Add(new ParamModel("idOwnUser", idOwnUser.Value.ToString()));
                if (dateFrom.HasValue) mParams.Add(new ParamModel("dateFrom", dateFrom.Value.ToString("MM/dd/yyyy")));
                if (dateTo.HasValue) mParams.Add(new ParamModel("dateTo", dateTo.Value.ToString("MM/dd/yyyy")));

                var restResponse = new HttpClientApiResult<Fund, object>()
                     .ResponseDataGet($"{uriBase}/api/Fund/Search2", mParams);

                if (restResponse?.IsValid ?? false)
                {
                    //res = restResponse.EntityList;
                    res.AddRange(restResponse.EntityList);
                }
            }
            catch (System.Exception ex) { }

            return res;
        }
    }
}
