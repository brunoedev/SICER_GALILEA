using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using SICER.EXT.TOSCR.Modelo;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Script.Serialization;
using SICER.COMMON.Tools;
using SICER.COMMON.Models;

namespace SICER.EXT.TOSCR.DAO
{
    public class SocioNegocio
    {


        public static BPartner findByCardCode(string cardCode)
        {
            BPartner res = null;
            try
            {
                var uriBase = bBPartner.GetUriBaseAddress();
                var lstParams = new List<ParamModel>();
                lstParams.Add(new ParamModel("cardCode", cardCode));
                var restResponse = RestCall.makeRequest(uriBase.AbsoluteUri + "BPartner/List", Method.GET, lstParams);
                if (restResponse.StatusCode == HttpStatusCode.OK)
                {
                    var lstres = new JavaScriptSerializer().Deserialize<List<BPartner>>(restResponse.Content);
                    res = lstres[0];
                }
            }
            catch (Exception) { }

            return res;
        }


        public static BPartner crearBP(BPartner bPartner)
        {
            BPartner model = null;
            try
            {
                var uriBase = bBPartner.GetUriBaseAddress();
                var method = string.Empty;

                bBPartner.GetMethodTemplate(bBpartnerMethodEnum.CreateBPartner, out method);
                //bBPartner.GetMethodTemplate(bBpartnerMethodEnum.CreateBPartner, out method);
                var restResp = RestCall.makeWebRequest(uriBase, method, "BPartner", bPartner);
                if (restResp.success)
                {
                    model = new JavaScriptSerializer().Deserialize<BPartner>(restResp.respuesta);
                }
            }
            catch (Exception) { }
            return model;
        }

        public static BPartner castBPXSToBPartner(BusinessPartnerXS model)
        {
            var bp = new BPartner();
            bp.CardCode = model.CardCode;
            bp.CardName = model.CardName;
            bp.LicTradNum = model.LicTradNum;
            bp.U_MSSL_BEC = model.EstadoContribuyente;
            bp.U_MSSL_BCC = model.CondicionContribuyente;
            bp.U_MSSL_BCD = model.CondicionDomiciliaria;
            bp.CardType = model.CardType;
            return bp;
        }

        public static BusinessPartnerXS buscarXS(string url, string database, string cardCode)
        {
            var res = new BusinessPartnerXS();
            try
            {
                var mParams = new List<ParamModel>();
                mParams.Add(new ParamModel("database", database));
                mParams.Add(new ParamModel("code", cardCode));
                var restResponse = RestCall.makeRequest(url + "/businessPartner/get.xsjs", Method.GET, mParams);
                if (restResponse.StatusCode == HttpStatusCode.OK)
                {
                    var jsonObj = JObject.Parse(restResponse.Content);
                    var lstres = JsonConvert.DeserializeObject<List<BusinessPartnerXS>>(jsonObj["data"].ToString());
                    res = lstres[0];
                }
            }
            catch (Exception) { }

            return res;
        }
    }
}
