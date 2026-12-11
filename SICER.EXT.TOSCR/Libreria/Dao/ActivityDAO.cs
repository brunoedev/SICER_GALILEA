using Newtonsoft.Json;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.DTOs;
using SICER.EXT.TOSCR.Libreria.Enums.UriColl;
using SICER.EXT.TOSCR.Libreria.Exception;
using SICER.EXT.TOSCR.Libreria.Helpers;
using SICER.EXT.TOSCR.Libreria.Models;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Net;
//using System.ServiceModel.Web;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Dao
{
    public static class ActivityDAO
    {

        public static ResponseModel<ResponseDTO> CreateActivity(ServiceActivity Activity)
        {

            
            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, ServiceActivity>()
                                        .ResponseDataPost($"{uriBase}/api/ServiceActivity", Activity);

            if ((result?.IsValid ?? false) == false)
            {
                
                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return result;
        }

        public static List<ServiceActivity> GetServiceActivities(int? idCompany = null,
                                                                 int? activityType = null,
                                                                 int? objectType = null,
                                                                 int? objectSubType = null,
                                                                 int? objectID = null,
                                                                 DateTime? executionDate = null,
                                                                 bool? isHidden = null)
        {

            var res = new List<ServiceActivity>();
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<ServiceActivity, object>()
                   .ResponseDataGet($"{uriBase}/api/ServiceActivity/Search?IdCompany={idCompany}&ActivityType={activityType}&ObjectType={objectType}&ObjectSubType={objectSubType}&ObjectID={objectID}&ExecutionDate={executionDate}&IsHidden={isHidden}");

                if (response.IsValid)
                {
                    res.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bActivityMethodEnum.GetActivities, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("idCompany", idCompany.ToString());
            //vals.Add("activityType", activityType.ToString());
            //vals.Add("objectType", objectType.ToString());
            //vals.Add("objectSubType", objectSubType.ToString());
            //vals.Add("objectID", objectID.ToString());
            //vals.Add("executionDate", executionDate.ToString());
            //vals.Add("isHidden", isHidden.HasValue ? Convert.ToInt32(isHidden).ToString() : null);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var obj = JsonConvert.DeserializeObject<List<ServiceActivity>>(tramaJson);

            return res;
        }

        public static ResponseModel<ResponseDTO> UpdateServiceActivity(ServiceActivity serviceActivity)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, ServiceActivity>()
                .ResponseDataPut($"{uriBase}/api/ServiceActivity", serviceActivity);

            if ((result?.IsValid ?? false) == false)
            {
                
                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return result;
        }
    }
}
