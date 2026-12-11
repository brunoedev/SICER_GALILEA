using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSCR.Modelo;
using System;
using System.Collections.Generic;
using System.Net;

namespace SICER.EXT.TOSCR.Services_Layer
{
    public class S_Layer
    {
        public const string LOGIN = "Login";
        public const string U_MSS_OCCW = "MSS_OHMW";
        public const string ITEM = "b1s/v1/Items";
        public const string BUSINESSPARTNER = "BusinessPartners";
        public const string ItemGroups = "b1s/v1/ItemGroups";
        public const string SalesTaxCodes = "b1s/v1/SalesTaxCodes";
        public const string Orders = "b1s/v1/Orders";
        public const string PriceLists = "b1s/v1/PriceLists";
        public const string final = "b1s/v1/Countries";
        public const string articulo = "b1s/v1/Items";
        //and U_MSS_WRE_Migrado  eq 'N'
        //and U_MSS_WRE_Migrado  eq 'N' 
        ////sistemas
        //public const string FondoProvisional = "IncomingPayments?$select=DocEntry,CardCode,CardName,U_MSS_CDOS,U_MSS_ABOR ,DocCurrency,CashSum,BankAccount,TransferSum,TaxDate,JournalRemarks,TransferReference,TransferAccount ,ControlAccount,DocRate, PaymentInvoices &$filter=U_MSS_SERIE eq 'PFON' and U_MSS_WRE_Migrado  eq 'N'";
        public const string FondoProvisional = "IncomingPayments?$select=DocEntry,CardCode,CardName,U_MSS_CDOS,U_MSS_ABOR ,DocCurrency,CashSum,BankAccount,TransferSum,TaxDate,JournalRemarks,TransferReference,TransferAccount ,ControlAccount,DocRate, PaymentInvoices &$filter=U_MSS_SERIE eq 'PFON' and U_SCR_MGD  eq 'N'"; 
        public const string Abogados = "BusinessPartners?$select = CardCode,EmailAddress,AliasName &$filter=CardType eq 'S'";
        public const string Actualizarfondo = "IncomingPayments";
        //public const string FondoAbono = "IncomingPayments?$select=DocEntry,CardCode,CardName,U_MSS_CDOS,U_MSS_ABOR ,DocCurrency,CashSum,BankAccount,TransferSum,TaxDate,JournalRemarks,TransferReference,TransferAccount ,ControlAccount ,DocRate, PaymentInvoices &$filter=U_MSS_SERIE eq 'ABEX' and U_MSS_WRE_Migrado  eq 'N' ";
        public const string FondoAbono = "IncomingPayments?$select=DocEntry,CardCode,CardName,U_MSS_CDOS,U_MSS_ABOR ,DocCurrency,CashSum,BankAccount,TransferSum,TaxDate,JournalRemarks,TransferReference,TransferAccount ,ControlAccount ,DocRate, PaymentInvoices &$filter=U_MSS_SERIE eq 'ABEX' and U_SCR_MGD  eq 'N' ";

        //public const string FondoProvisionalcancelados = "IncomingPayments?$select=DocEntry,CardCode,CardName,U_MSS_NROPF  &$filter=U_MSS_SERIE eq 'PFON' and U_MSS_WRE_Migrado  eq 'Y' and Cancelled eq 'Y' ";
        public const string FondoProvisionalcancelados = "IncomingPayments?$select=DocEntry,CardCode,CardName,U_MSS_NROPF  &$filter=U_MSS_SERIE eq 'PFON' and U_SCR_MGD eq 'Y' and Cancelled eq 'Y' ";



        public static string _ResponseSL { get; set; }
        public static T RequestSL<T>(string ipSL, string rutaServicio, Method method, HttpStatusCode statusCode, ref string sessionID, ref string routeID,
     out ResponseErrorModelSL error, dynamic body = null, int? nResultados = null) where T : class
        {

            T entity = null;
            error = null;
            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                var client = new RestClient(ipSL);
                //client.Authenticator = new HttpBasicAuthenticator(ParamConfigs.WS_ARQSOFT_USER, ParamConfigs.WS_ARQSOFT_PASS);
                var request = new RestRequest(rutaServicio, method);
                request.AddHeader("Content-Type", "application/json");

                if (nResultados.HasValue)
                    request.AddHeader("Prefer", String.Format("odata.maxpagesize={0}", nResultados.Value));

                if (!String.IsNullOrEmpty(sessionID))
                    request.AddCookie("B1SESSION", sessionID);
                if (!String.IsNullOrEmpty(routeID))
                    request.AddCookie("ROUTEID", routeID);

                if (body != null)
                    request.AddParameter("application/json", JsonConvert.SerializeObject(body, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }), ParameterType.RequestBody);
                //request.AddJsonBody(body);
                //request.AddBody(JsonConvert.SerializeObject(body, Formatting.None));
                //var jsonEnviado = JsonConvert.SerializeObject(sn.Clase, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                IRestResponse response = client.Execute(request);

                if (response.ErrorException != null)
                    throw response.ErrorException;

                if (response.StatusCode != HttpStatusCode.BadGateway)
                {
                    if (response.StatusCode == statusCode)
                    {
                        if (request.Resource.Contains(LOGIN))
                        {
                            sessionID = response.Cookies[0].Value.ToString();
                            routeID = response.Cookies[1].Value.ToString();
                            _ResponseSL = "error";
                        }

                        entity = JsonConvert.DeserializeObject<T>(response.Content);
                    }

                    else
                        error = JsonConvert.DeserializeObject<ResponseErrorModelSL>(response.Content);
                    _ResponseSL = "OK";
                }

            }
            catch (Exception)
            {
                _ResponseSL = "error";
                throw;

            }

            return entity;



        }



        //////////////////////////////////////////////////////////

        public static List<FondoProvisional> listafondo(string ipSL, string rutaServicio, Method method, HttpStatusCode statusCode, ref string sessionID, ref string routeID,
     out ResponseErrorModelSL error, dynamic body = null, int? nResultados = null)
        {

            //List<ListaFondoProvisional> entity = new List<ListaFondoProvisional>();

            ListaFondoProvisional entity = new ListaFondoProvisional();
            List<FondoProvisional> lista = new List<FondoProvisional>();


            error = null;
            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                var client = new RestClient(ipSL);
                //client.Authenticator = new HttpBasicAuthenticator(ParamConfigs.WS_ARQSOFT_USER, ParamConfigs.WS_ARQSOFT_PASS);
                var request = new RestRequest(rutaServicio, method);
                request.AddHeader("Content-Type", "application/json");



                if (nResultados.HasValue)
                    request.AddHeader("Prefer", String.Format("odata.maxpagesize={0}", nResultados.Value));

                if (!String.IsNullOrEmpty(sessionID))
                    request.AddCookie("B1SESSION", sessionID);
                if (!String.IsNullOrEmpty(routeID))
                    request.AddCookie("ROUTEID", routeID);

                if (body != null)
                    request.AddParameter("application/json", JsonConvert.SerializeObject(body, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }), ParameterType.RequestBody);
                //request.AddJsonBody(body);
                //request.AddBody(JsonConvert.SerializeObject(body, Formatting.None));
                //var jsonEnviado = JsonConvert.SerializeObject(sn.Clase, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                IRestResponse response = client.Execute(request);

                if (response.ErrorException != null)
                    throw response.ErrorException;

                if (response.StatusCode != HttpStatusCode.BadGateway)
                {
                    if (response.StatusCode == statusCode)
                    {
                        if (request.Resource.Contains(LOGIN))
                        {
                            sessionID = response.Cookies[0].Value.ToString();
                            routeID = response.Cookies[1].Value.ToString();
                            _ResponseSL = "error";
                        }

                        entity = JsonConvert.DeserializeObject<ListaFondoProvisional>(response.Content);
                        lista = entity.value;
                    }

                    else
                        error = JsonConvert.DeserializeObject<ResponseErrorModelSL>(response.Content);
                    _ResponseSL = "OK";
                }

            }
            catch (Exception)
            {
                _ResponseSL = "error";
                throw;

            }

            return lista;

        }


        public static List<Fondocancelado> listafondocancelados(string ipSL, string rutaServicio, Method method, HttpStatusCode statusCode, ref string sessionID, ref string routeID,
  out ResponseErrorModelSL error, dynamic body = null, int? nResultados = null)
        {

            //List<ListaFondoProvisional> entity = new List<ListaFondoProvisional>();

            //ListaFondoProvisional entity = new ListaFondoProvisional();
            List<Fondocancelado> lista = new List<Fondocancelado>();


            error = null;
            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                var client = new RestClient(ipSL);
                //client.Authenticator = new HttpBasicAuthenticator(ParamConfigs.WS_ARQSOFT_USER, ParamConfigs.WS_ARQSOFT_PASS);
                var request = new RestRequest(rutaServicio, method);
                request.AddHeader("Content-Type", "application/json");



                if (nResultados.HasValue)
                    request.AddHeader("Prefer", String.Format("odata.maxpagesize={0}", nResultados.Value));

                if (!String.IsNullOrEmpty(sessionID))
                    request.AddCookie("B1SESSION", sessionID);
                if (!String.IsNullOrEmpty(routeID))
                    request.AddCookie("ROUTEID", routeID);

                if (body != null)
                    request.AddParameter("application/json", JsonConvert.SerializeObject(body, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }), ParameterType.RequestBody);
                //request.AddJsonBody(body);
                //request.AddBody(JsonConvert.SerializeObject(body, Formatting.None));
                //var jsonEnviado = JsonConvert.SerializeObject(sn.Clase, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                IRestResponse response = client.Execute(request);

                if (response.ErrorException != null)
                    throw response.ErrorException;

                if (response.StatusCode != HttpStatusCode.BadGateway)
                {
                    if (response.StatusCode == statusCode)
                    {
                        if (request.Resource.Contains(LOGIN))
                        {
                            sessionID = response.Cookies[0].Value.ToString();
                            routeID = response.Cookies[1].Value.ToString();
                            _ResponseSL = "error";
                        }

                        dynamic json = JsonConvert.DeserializeObject(response.Content);

                        var objRes = JArray.Parse(json.value.ToString());

                        if (objRes != null)
                        {
                            foreach (var item in objRes)
                            {
                                var objlista = JsonConvert.DeserializeObject<Fondocancelado>(item.ToString());
                                lista.Add(objlista);
                            }
                        }



                        //entity = JsonConvert.DeserializeObject<ListaFondoProvisional>(response.Content);
                        //lista = entity.value;
                    }

                    else
                        error = JsonConvert.DeserializeObject<ResponseErrorModelSL>(response.Content);
                    _ResponseSL = "OK";
                }

            }
            catch (Exception)
            {
                _ResponseSL = "error";
                throw;

            }

            return lista;

        }


        public static List<SocioAbogado> listasocio(string ipSL, string rutaServicio, Method method, HttpStatusCode statusCode, ref string sessionID, ref string routeID,
     out ResponseErrorModelSL error, dynamic body = null, int? nResultados = null)
        {

            ListaAbogado entity = new ListaAbogado();
            List<SocioAbogado> lista = new List<SocioAbogado>();
            error = null;
            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
                var client = new RestClient(ipSL);
                //client.Authenticator = new HttpBasicAuthenticator(ParamConfigs.WS_ARQSOFT_USER, ParamConfigs.WS_ARQSOFT_PASS);
                var request = new RestRequest(rutaServicio, method);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Prefer", "odata.maxpagesize=0");

                if (nResultados.HasValue)
                    request.AddHeader("Prefer", String.Format("odata.maxpagesize={0}", nResultados.Value));

                if (!String.IsNullOrEmpty(sessionID))
                    request.AddCookie("B1SESSION", sessionID);
                if (!String.IsNullOrEmpty(routeID))
                    request.AddCookie("ROUTEID", routeID);

                if (body != null)
                    request.AddParameter("application/json", JsonConvert.SerializeObject(body, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }), ParameterType.RequestBody);
                //request.AddJsonBody(body);
                //request.AddBody(JsonConvert.SerializeObject(body, Formatting.None));
                //var jsonEnviado = JsonConvert.SerializeObject(sn.Clase, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                IRestResponse response = client.Execute(request);

                if (response.ErrorException != null)
                    throw response.ErrorException;

                if (response.StatusCode != HttpStatusCode.BadGateway)
                {
                    if (response.StatusCode == statusCode)
                    {
                        if (request.Resource.Contains(LOGIN))
                        {
                            sessionID = response.Cookies[0].Value.ToString();
                            routeID = response.Cookies[1].Value.ToString();
                            _ResponseSL = "error";
                        }

                        //

                        //dynamic json = JsonConvert.DeserializeObject(response.Content);

                        //var objRes = JArray.Parse(json.value.ToString());

                        //if (objRes != null)
                        //{
                        //    foreach (var item in objRes)
                        //    {
                        //        var objsocio = JsonConvert.DeserializeObject<SocioAbogado>(item.ToString());
                        //        lista.Add(objsocio);
                        //    }
                        //}

                        //

                        entity = JsonConvert.DeserializeObject<ListaAbogado>(response.Content);
                        lista = entity.value;

                    }

                    else
                        error = JsonConvert.DeserializeObject<ResponseErrorModelSL>(response.Content);
                    _ResponseSL = "OK";
                }

            }
            catch (Exception)
            {
                _ResponseSL = "error";
                throw;

            }

            return lista;



        }


    }
}

