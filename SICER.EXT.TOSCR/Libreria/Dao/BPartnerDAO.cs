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
    public static class BPartnerDAO
    {

        public static BPartner GetBPartnerById(int iId, bool bValidateNullResponse = false)
        {
            BPartner bPartner = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<BPartner, object>()
                    .ResponseDataGet($"{uriBase}/api/BPartner/{iId}");

                if (response.IsValid)
                {
                    bPartner = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (bValidateNullResponse && bPartner == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(BPartner)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(BPartner)} con ID N° {iId} no ha sido identificado.");
            }
            return bPartner;
        }

        public static ResponseModel<ResponseDTO> CreateBPartner(BPartner bPartner)
        {
            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, BPartner>()
                                        .ResponseDataPost($"{uriBase}/api/BPartner", bPartner);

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
            //GetUriTemp(out baseAddress, out t, bBpartnerMethodEnum.CreateBPartner, out requestMethod);

            //candidate = new Uri($"{baseAddress}BPartner");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(bPartner);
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

            //return JsonConvert.DeserializeObject<BPartner>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> UpdateBPartner(BPartner bPartner)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, BPartner>()
                .ResponseDataPut($"{uriBase}/api/BPartner", bPartner);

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
            //GetUriTemp(out baseAddress, out t, bBpartnerMethodEnum.UpdateBPartner, out requestMethod);

            //candidate = new Uri($"{baseAddress}BPartner");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(bPartner);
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

            //return JsonConvert.DeserializeObject<BPartner>(tramaJson);
        }

        public static List<BPartner> GetPendentsBPartnerToSAP(int iIdCompany)
        {
            List<BPartner> obj = new List<BPartner>();
            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var restResponse = new HttpClientApiResult<BPartner, object>()
                   .ResponseDataGet($"{uriBase}/api/BPartner/PartnersPendents?id={iIdCompany}");

                if (restResponse?.IsValid ?? false)
                {
                    obj.AddRange(restResponse.EntityList);
                }
            }
            catch (System.Exception ex) { }

            return obj;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bBpartnerMethodEnum.GetPendentsBPartnerToSAP, out requestMethod);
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

            //return JsonConvert.DeserializeObject<List<BPartner>>(tramaJson);
        }

        public static List<BPartner> Search(int idCompany, string cardCode = "", string cardName = "", string cardType = "", string licTradNum = "")
        {
            List<BPartner> bPartners = new List<BPartner>();

            
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<BPartner, object>()
                   .ResponseDataGet($"{uriBase}/api/BPartner/Search?IdCompany={idCompany}&CardName={cardName}&CardCode={cardCode}&CardType={cardType}&LicTradNum={licTradNum}");

                if (response.IsValid)
                {
                    bPartners.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }
            

            return bPartners;
        }
    }
}
