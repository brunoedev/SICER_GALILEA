using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.DTOs;
using SICER.EXT.TOSAP.Libreria.Exception;
//using SICER.COMMON.UriColl.BSL;
using SICER.EXT.TOSAP.Libreria.Helpers;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.ServiceModel.Web;

namespace SICER.EXT.TOSAP.Libreria.Dao
{
    public static class ExpRepoTraceDAO
    {

        public static List<ExpRepoTrace> GetExpRepoTraceByIdExpRepo(int iIdExpRepo)
        {
            List<ExpRepoTrace> expReportrace = new List<ExpRepoTrace>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<ExpRepoTrace, object>()
                   .ResponseDataGet($"{uriBase}/api/ExpRepoTrace/{iIdExpRepo}");

                if (response.IsValid)
                {
                    expReportrace.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }

            if (expReportrace == null) expReportrace = new List<ExpRepoTrace>();

            return expReportrace;

        }

        public static ResponseModel<ResponseDTO> CreateExpRepoTrace(ExpRepoTrace expRepoTrace)
        {
            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, ExpRepoTrace>()
                                        .ResponseDataPost($"{uriBase}/api/ExpRepoTrace", expRepoTrace);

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
            //GetUriTemp(out baseAddress, out t, bExpRepoTraceMethodEnum.CreateExpRepoTrace, out requestMethod);

            //candidate = new Uri($"{baseAddress}expRepoTrace");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(expRepoTrace);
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

            //return JsonConvert.DeserializeObject<ExpRepoTrace>(tramaJson);
        }

        public static void DeleteExpReport(ExpRepoTrace expRepoTrace)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var delExpo = new DeleteId()
            {
                id = expRepoTrace.Id
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}​/api​/ExpRepoTrace", delExpo);
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bExpRepoTraceMethodEnum.DeleteExpRepoTrace, out requestMethod);

            //candidate = new Uri($"{baseAddress}expRepoTrace");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(expRepoTrace);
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
