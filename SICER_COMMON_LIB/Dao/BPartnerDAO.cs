using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.COMMON.Dao
{
    public static class BPartnerDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bBpartnerMethodEnum method, out string requestMethod)
        {
            baseAddress = bBPartner.GetUriBaseAddress();
            t = bBPartner.GetMethodTemplate(method, out requestMethod);
        }

        public static BPartner GetBPartnerById(int iId, bool bValidateNullResponse = false)
        {
            BPartner bPartner = null;
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bBpartnerMethodEnum.GetBPartner, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", iId.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            bPartner = JsonConvert.DeserializeObject<BPartner>(tramaJson);
            if (bValidateNullResponse && bPartner == null)
            {
                throw new Exception($"El objeto {nameof(BPartner)} con ID N° {iId} no ha sido identificado.");
            }
            return bPartner;
        }

        public static BPartner CreateBPartner(BPartner bPartner)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bBpartnerMethodEnum.CreateBPartner, out requestMethod);

            candidate = new Uri($"{baseAddress}BPartner");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(bPartner);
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

            return JsonConvert.DeserializeObject<BPartner>(tramaJson);
        }

        public static BPartner UpdateBPartner(BPartner bPartner)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bBpartnerMethodEnum.UpdateBPartner, out requestMethod);

            candidate = new Uri($"{baseAddress}BPartner");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(bPartner);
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

            return JsonConvert.DeserializeObject<BPartner>(tramaJson);
        }

        public static List<BPartner> GetPendentsBPartnerToSAP(int iIdCompany)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bBpartnerMethodEnum.GetPendentsBPartnerToSAP, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", iIdCompany.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<List<BPartner>>(tramaJson);
        }

        public static List<BPartner> Search(int idCompany, string cardCode = "", string cardName = "", string cardType = "", string licTradNum = "")
        {
            List<BPartner> bPartners = new List<BPartner>();
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bBpartnerMethodEnum.GetBPartners, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany.ToString());
            vals.Add("cardCode", cardCode);
            vals.Add("cardName", cardName);
            vals.Add("cardType", cardType);
            vals.Add("licTradNum", licTradNum);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            bPartners = JsonConvert.DeserializeObject<List<BPartner>>(tramaJson);

            return bPartners;
        }
    }
}
