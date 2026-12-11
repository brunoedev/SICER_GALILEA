using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSAP.Libreria.SAP.Commons;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Domains;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Exception;
//using SICER.EXT.TOSAP.Libreria.UriColl.ASL;
using System.Configuration;
using System.Net;

namespace SICER.EXT.TOSAP.Libreria.SAP.XSEngine.XsMethods
{
    public class LocalizationXS : RestCall
    {
        public LocalizationConfig GetLocalizationConfig(string database, string specificConfig = "")
        {
            //SERVICIO XS-ENGINE PARA VALIDAR SI LA COMPAÑÍA SAP ES UNA EMPRESA AGENTE RETENEDOR
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse iResponse = MakeRequest(
                $"{uriBase}localization/getConfig.xsjs?database={database}&specificConfig={specificConfig}"
                , Method.GET
                , null
                , null
                , null);

            if (iResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception(
                    $"[XSEngine.Exception](GetLocalizationConfig) Message: {new XsExceptionHandler(iResponse.Content).ErrorMessage}");
            }

            return JsonConvert.DeserializeObject<LocalizationConfig>(iResponse.Content);
        }

        public string GetSpecificConfig(string database, string specificConfig = "")
        {
            //SERVICIO XS-ENGINE PARA VALIDAR SI LA COMPAÑÍA SAP ES UNA EMPRESA AGENTE RETENEDOR
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPXSEngine");

            IRestResponse iResponse = MakeRequest(
                $"{uriBase}localization/getConfig.xsjs?database={database}&specificConfig={specificConfig}"
                , Method.GET
                , null
                , null
                , null);

            if (iResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new System.Exception(
                    $"[XSEngine.Exception](GetLocalizationConfig) Message: {new XsExceptionHandler(iResponse.Content).ErrorMessage}");
            }

            var config = JObject.Parse(iResponse.Content);
            return (string)config["data"][0][specificConfig];
        }
    }
}
