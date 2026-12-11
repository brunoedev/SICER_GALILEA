using SICER.EXT.TOSCR.Modelo;
using RestSharp;
using SICER.COMMON.Domains;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Helper
{
    public class RestCall
    {
        //public static IRestResponse makeRequest(string urlRequest, Method method, List<ParamModel> parameters = null, object body = null)
        //{

        //    var res = new RestClient(urlRequest);
        //    var request = new RestRequest(method);
        //    request.RequestFormat = DataFormat.Json;

        //    if (parameters != null && parameters.Count > 0)
        //    {
        //        foreach (var item in parameters)
        //        {
        //            request.AddParameter(item.name, item.value);
        //        }
        //    }

        //    if (body != null)
        //        request.AddBody(body);

        //    IRestResponse response = res.Execute(request);
        //    return response;
        //}

        public static ResponseModel makeWebRequest(Uri baseAddress, string method, string objCall, object body)
        {
            var res = new ResponseModel();

            try
            {
                string mResponse = string.Empty;
                Uri mUri = new Uri(baseAddress.ToString() + objCall);

                var js = new JavaScriptSerializer();
                string postData = js.Serialize(body);
                byte[] data = Encoding.UTF8.GetBytes(postData);


                //TpFund fund2 = js.Deserialize<TpFund>(body.ToString());
                //var ele = JsonConvert.SerializeObject(body);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(mUri);
                request.Method = method;
                request.ContentLength = data.Length;
                request.ContentType = "application/json";
                request.GetRequestStream().Write(data, 0, data.Length);

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                mResponse = reader.ReadToEnd();
                res.respuesta = mResponse;

                TpFund fund = js.Deserialize<TpFund>(mResponse);
                //var resul = (fund.TpFundCode).ToString();

                res.id = (fund.Id).ToString();
            }
            catch (WebException we)
            {
                res.success = false;
                HttpStatusCode cod = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                res.error = reader.ReadToEnd();
            }
            catch (Exception ex)
            {
                res.success = false;
                res.error = ex.Message;
            }

            return res;
        }


    }
}
