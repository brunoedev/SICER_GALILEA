using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Domains;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Exception;
using System.Configuration;
//using SICER.COMMON.UriColl.ASL;
using System.Net;
using System.Text;

namespace SICER.EXT.TOSAP.Libreria.SAP.XSEngine.XsMethods
{
    public class SeriesXS : RestCall
    {
        public Series GetSeries(string database, string series = "", string objectCode = "")
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            //SERVICIO XS-ENGINE PARA OBTENER LAS SERIES DE DOCUMENTO DE SAP
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append($"{uriBase}series/get.xsjs?");
            stringBuilder.AppendFormat("?database={0}", database);

            if (!string.IsNullOrEmpty(series)) stringBuilder.AppendFormat("&series={0}", series);
            if (!string.IsNullOrEmpty(objectCode)) stringBuilder.AppendFormat("&objectCode={0}", objectCode);

            IRestResponse iResponse = MakeRequest(stringBuilder.ToString()
                , Method.GET
                , null
                , null
                , null);

            if (iResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception(
                    $"[XSEngine.Exception](GetSeries) Message: {new XsExceptionHandler(iResponse.Content).ErrorMessage}");
            }

            return JsonConvert.DeserializeObject<Series>(iResponse.Content);
        }
    }
}
