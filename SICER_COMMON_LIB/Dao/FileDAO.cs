using Newtonsoft.Json;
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
    public static class FileDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bFileMethodEnum method, out string requestMethod)
        {
            baseAddress = bFile.GetUriBaseAddress();
            t = bFile.GetMethodTemplate(method, out requestMethod);
        }

        public static Domains.File GetFileById(int id, bool bValidateNullResponse = false)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bFileMethodEnum.GetFile, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", id.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            var file = JsonConvert.DeserializeObject<Domains.File>(tramaJson);

            if (bValidateNullResponse && file == null)
            {
                throw new Exception($"El objeto {nameof(Domains.File)} con ID N° {id} no ha sido identificado.");
            }

            return file;
        }

        public static List<Domains.File> GetFiles(string idCompany = "", string idExpense = "", string idExReport = "")
        {
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bFileMethodEnum.GetFiles, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany);
            vals.Add("idExpense", idExpense);
            vals.Add("idExReport", idExReport);

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            return JsonConvert.DeserializeObject<List<Domains.File>>(tramaJson);
        }

        public static Domains.File CreateFile(Domains.File file)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bFileMethodEnum.CreateFile, out requestMethod);

            candidate = new Uri($"{baseAddress}file");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(file);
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

            return JsonConvert.DeserializeObject<Domains.File>(tramaJson);
        }

        public static Domains.File UpdateFile(Domains.File file)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            GetUriTemp(out baseAddress, out t, bFileMethodEnum.UpdateFile, out requestMethod);

            candidate = new Uri($"{baseAddress}file");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(file);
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

            return JsonConvert.DeserializeObject<Domains.File>(tramaJson);
        }

        public static void DeleteFile(Domains.File file)
        {

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            string requestMethod;
            GetUriTemp(out baseAddress, out t, bFileMethodEnum.DeleteFile, out requestMethod);

            candidate = new Uri($"{baseAddress}file");
            tm = t.Match(baseAddress, candidate);

            string postData = new JavaScriptSerializer().Serialize(file);
            byte[] data = Encoding.UTF8.GetBytes(postData);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;
            request.Headers.Set("Pragma", "no-cache");
            request.ContentLength = data.Length;
            request.ContentType = "application/json";
            request.GetRequestStream().Write(data, 0, data.Length);
            request.GetResponse();
        }

    }
}
