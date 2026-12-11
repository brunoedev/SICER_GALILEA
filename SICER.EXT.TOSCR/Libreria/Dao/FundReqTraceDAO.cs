
using Newtonsoft.Json;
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
    public static class FundReqTraceDAO
    {
       

        public static List<FundReqTrace> GetFundReqTraceByIdFundReq(int iIdFundReq)
        {
            List<FundReqTrace> fundReqTrace = new List<FundReqTrace>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<FundReqTrace, object>()
                   .ResponseDataGet($"{uriBase}/api/FundReqTrace/{iIdFundReq}");

                if (response.IsValid)
                {
                    fundReqTrace.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }

            if (fundReqTrace == null) fundReqTrace = new List<FundReqTrace>();

            return fundReqTrace;
            //List<FundReqTrace> bFundReqTracelist = null; ;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bFundReqTraceMethodEnum.GetFundReqTraces, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("idFundRequest", iIdFundReq.ToString());

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //bFundReqTracelist = JsonConvert.DeserializeObject<List<FundReqTrace>>(tramaJson);

            //if (bFundReqTracelist == null) bFundReqTracelist = new List<FundReqTrace>();

            //return bFundReqTracelist;
        }

        public static ResponseModel<ResponseDTO> CreateFundReqTrace(FundReqTrace fundReqTrace)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, FundReqTrace>()
                                        .ResponseDataPost($"{uriBase}/api/FundReqTrace", fundReqTrace);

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
            //GetUriTemp(out baseAddress, out t, bFundReqTraceMethodEnum.CreateFundReqTrace, out requestMethod);

            //candidate = new Uri($"{baseAddress}FundReqTrace");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundReqTrace);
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

            //return JsonConvert.DeserializeObject<FundReqTrace>(tramaJson);
        }

        public static void DeleteFundReqTrace(FundReqTrace fundReqTrace)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var delFundReq = new DeleteId()
            {
                id = fundReqTrace.Id
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}​/api​/FundReqTrace", delFundReq);
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bFundReqTraceMethodEnum.DeleteFundReqTrace, out requestMethod);

            //candidate = new Uri($"{baseAddress}FundReqTrace");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(fundReqTrace);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }
    }
}

