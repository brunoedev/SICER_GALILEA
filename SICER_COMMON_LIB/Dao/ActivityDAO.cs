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
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.COMMON.Dao
{
    public static class ActivityDAO
    {

        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bActivityMethodEnum method, out string requestMethod)
        {
            baseAddress = bActivity.GetUriBaseAddress();
            t = bActivity.GetMethodTemplate(method, out requestMethod);
        }

        public static ServiceActivity CreateActivity(ServiceActivity Activity)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bActivityMethodEnum.CreateActivity, out requestMethod);

            candidate = new Uri($"{baseAddress}Activity");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(Activity);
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

            return JsonConvert.DeserializeObject<ServiceActivity>(tramaJson);
        }

        public static List<ServiceActivity> GetServiceActivities(int? idCompany = null,
                                                                 int? activityType = null,
                                                                 int? objectType = null,
                                                                 int? objectSubType = null,
                                                                 int? objectID = null,
                                                                 DateTime? executionDate = null,
                                                                 bool? isHidden = null)
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bActivityMethodEnum.GetActivities, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany.ToString());
            vals.Add("activityType", activityType.ToString());
            vals.Add("objectType", objectType.ToString());
            vals.Add("objectSubType", objectSubType.ToString());
            vals.Add("objectID", objectID.ToString());
            vals.Add("executionDate", executionDate.ToString());
            vals.Add("isHidden", isHidden.HasValue ? Convert.ToInt32(isHidden).ToString() : null);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var obj = JsonConvert.DeserializeObject<List<ServiceActivity>>(tramaJson);

            return obj;
        }

        public static ResponseModel<ResponseDTO> UpdateServiceActivity(ServiceActivity serviceActivity)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, ServiceActivity>()
                .ResponseDataPut($"{uriBase}/api/ServiceActivity", serviceActivity);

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
