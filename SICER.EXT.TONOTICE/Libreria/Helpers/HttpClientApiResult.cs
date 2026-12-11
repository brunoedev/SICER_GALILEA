using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TONOTICE.Libreria.DTOs;
using SICER.EXT.TONOTICE.Libreria.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TONOTICE.Libreria.Helpers
{
    public class HttpClientApiResult<T, U> where T : class where U : class
    {
        public ResponseModel<T> ResponseDataGet(string UrlApi, U entity = null)
        {
            return ResponseData(UrlApi, Method.GET, entity);
        }

        public ResponseModel<T> ResponseDataGet(string UrlApi, List<ParamModel> parameters)
        {
            return ResponseData(UrlApi, Method.GET, null, parameters);
        }

        public ResponseModel<T> ResponseDataPost(string UrlApi, U entity)
        {
            return ResponseData(UrlApi, Method.POST, entity);
        }

        public ResponseModel<T> ResponseDataPut(string UrlApi, U entity)
        {
            return ResponseData(UrlApi, Method.PUT, entity);
        }

        public ResponseModel<T> ResponseDataDelete(string UrlApi, U entity)
        {
            return ResponseData(UrlApi, Method.DELETE, entity);
        }

        private ResponseModel<T> ResponseData(string UrlApi, Method method, U entity = null, List<ParamModel> parameters = null)
        {
            string URL = UrlApi;
            ResponseModel<T> responsemodel = new ResponseModel<T>();
            AuditResponse auditResponse = new AuditResponse();
            string json = string.Empty;
            try
            {
                RestClient client = new RestClient(URL);
                RestRequest request = new RestRequest(method)
                {
                    RequestFormat = DataFormat.Json,
                    Timeout = 600000
                };

                if (entity != null)
                {
                    request.AddJsonBody(entity);
                }

                if (parameters != null && parameters.Count > 0)
                {
                    foreach (var item in parameters)
                    {
                        request.AddParameter(item.name, item.value);
                    }
                }

#if DEBUG
                var fullUrl = client.BuildUri(request);
                string postData = JsonConvert.SerializeObject(entity);
#endif
                IRestResponse response = client.Execute(request);

                if (response.IsSuccessful)
                {
                    json = response.Content;
                    responsemodel = JsonConvert.DeserializeObject<ResponseModel<T>>(json);
                }
                else
                {
                    responsemodel = new ResponseModel<T>();
                    responsemodel.IsValid = false;
                    auditResponse.responseCode = "-1";
                    auditResponse.responseMessage = response.StatusDescription;
                    auditResponse.statusCode = (int)response.StatusCode;

                    responsemodel.auditResponse = auditResponse;
                }

                if (responsemodel == null)
                {
                    responsemodel = new ResponseModel<T>();
                    responsemodel.IsValid = false;
                    auditResponse.responseCode = "-2";
                    auditResponse.responseMessage = "No se pudo establecer conexión con el servidor";
                    auditResponse.statusCode = 404; // Not found

                    responsemodel.auditResponse = auditResponse;
                }


            }
            catch (System.Exception)
            {
                responsemodel.IsValid = false;
                auditResponse.responseCode = "-5";
                auditResponse.responseMessage = $"Ocurrió un error inesperado"; //ex.Message
                auditResponse.statusCode = 400; // Petición incorrecta
                responsemodel.auditResponse = auditResponse;
            }

            return responsemodel;
        }
    }
}
