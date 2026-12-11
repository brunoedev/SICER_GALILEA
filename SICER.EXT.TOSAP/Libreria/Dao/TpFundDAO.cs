using Newtonsoft.Json;
using SICER.EXT.TOSAP.Herramientas;
using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.DTOs;
using SICER.EXT.TOSAP.Libreria.Exception;
using SICER.EXT.TOSAP.Libreria.Helpers;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.ServiceModel.Web;

namespace SICER.EXT.TOSAP.Libreria.Dao
{
    public static class TpFundDAO
    {

        public static TpFund GetTpFundById(int iId, bool bValidateNullResponse = false)
        {
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.GetTpFund, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("id", iId.ToString());

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var tpFund = JsonConvert.DeserializeObject<TpFund>(tramaJson);
            TpFund tpFund = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<TpFund, object>()
                    .ResponseDataGet($"{uriBase}/api/TpFund/{iId}");

                if (response.IsValid)
                {
                    tpFund = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (bValidateNullResponse && tpFund == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(TpFund)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(TpFund)} con ID N° {iId} no ha sido identificado.");
            }

            return tpFund;
        }

        public static TpFund CreateTpFund(TpFund tpFund)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, TpFund>()
                                        .ResponseDataPost($"{uriBase}/api/TpFund", tpFund);

            tpFund.Id = result.Entity.Id;

            if ((result?.IsValid ?? false) == false)
            {
                tpFund = new TpFund();

                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor",

                     }, HttpStatusCode.InternalServerError);
            }

            return tpFund;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.CreateTpFund, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFund);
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

            //return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> UpdateTpFund(TpFund tpFund)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, TpFund>()
                .ResponseDataPut($"{uriBase}/api/TpFund", tpFund);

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

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.UpdateTpFund, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFund);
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

            //return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }

        public static void DeleteTpFund(TpFund tpFund)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var deltpFund = new DeleteModel()
            {
                id = tpFund.Id,
                idUpdUser = tpFund.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}/api/TpFund", deltpFund);

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.DeleteTpFund, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFund");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFund);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }

        public static List<TpFund> GetTpFunds(string idCompany = "", string idPolicy = "", string tpFundCode = "",
                                                     string tpFundName = "", string idBPartner = "", string orderCode = "")
        {

            List<TpFund> tpFunds = new List<TpFund>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<TpFund, object>()
                   .ResponseDataGet($"{uriBase}/api/TpFund/Search?IdCompany={idCompany}&IdPolicy={idPolicy}&TpFundCode={tpFundCode}&TpFundName={tpFundName}&IdBPartner={idBPartner}&OrderCode={orderCode}");

                if (response.IsValid)
                {
                    tpFunds.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            return tpFunds;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bTpFundMethodEnum.GetTpFunds, out requestMethod);
            //vals = new NameValueCollection();
            //if (!string.IsNullOrEmpty(idCompany)) vals.Add("idCompany", idCompany);
            //if (!string.IsNullOrEmpty(idPolicy)) vals.Add("idPolicy", idPolicy);
            //if (!string.IsNullOrEmpty(tpFundCode)) vals.Add("tpFundCode", tpFundCode);
            //if (!string.IsNullOrEmpty(tpFundName)) vals.Add("tpFundName", tpFundName);
            //if (!string.IsNullOrEmpty(idBPartner)) vals.Add("idBPartner", idBPartner);
            //if (!string.IsNullOrEmpty(orderCode)) vals.Add("orderCode", orderCode);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //var tpFundList = JsonConvert.DeserializeObject<List<TpFund>>(tramaJson);

            //return tpFundList;
        }

        public static ResponseModel<ResponseDTO> CommitTpBalance(string id, string commitBalance, string currCode, string exchangeRate)
        {

            TpFund tpFund;
            Company company;
            decimal dCommitBalance;

            StreamReader reader;
            int iIdTpFund;
            decimal dExchangeRate;

            string idTpFund = id;

            try
            {
                if (string.IsNullOrEmpty(idTpFund) || string.IsNullOrEmpty(commitBalance) || string.IsNullOrEmpty(currCode))
                {
                    //throw new Exception("Los parámetros de entrada son obligatorios.");
                    throw new WebFaultException<FundException>(
                        new FundException()
                        {
                            Codigo = "-1",
                            Descripcion = "Los parámetros de entrada son obligatorios.",

                        }, HttpStatusCode.BadRequest);
                }
                else
                {
                    if (!int.TryParse(idTpFund, out iIdTpFund))
                    {
                        //throw new Exception("El valor IdTpFund para el fondo es inválido.");
                        throw new WebFaultException<FundException>(
                           new FundException()
                           {
                               Codigo = "-2",
                               Descripcion = "El valor IdTpFund para el fondo es inválido.",

                           }, HttpStatusCode.BadRequest);
                    }

                    if (!decimal.TryParse(commitBalance, out dCommitBalance))
                    {
                        //throw new Exception("El parámetro 'commitBalance' tiene un valor inválido.");
                        throw new WebFaultException<FundException>(
                            new FundException()
                            {
                                Codigo = "-3",
                                Descripcion = "El parámetro 'commitBalance' tiene un valor inválido.",

                            }, HttpStatusCode.BadRequest);
                    }
                }

                tpFund = TpFundDAO.GetTpFundById(iIdTpFund, true);
                company = CompanyDAO.GetCompanyById(tpFund.IdCompany, true);

                if (tpFund.FundCurr != currCode && (string.IsNullOrEmpty(exchangeRate) || !decimal.TryParse(exchangeRate, out dExchangeRate)))
                {
                    //throw new Exception("Es requerido el tipo de cambio para poder comprometer el importe especificado en diferente moneda.");
                    throw new WebFaultException<FundException>(
                          new FundException()
                          {
                              Codigo = "-5",
                              //Descripcion = "El monto a comprometer debe corresponder a la moneda del fondo del cliente.",
                              Descripcion = "Es requerido el tipo de cambio para poder comprometer el importe especificado en diferente moneda.",

                          }, HttpStatusCode.NotFound);
                }
                else if (tpFund.FundCurr != currCode && decimal.Parse(exchangeRate) == 0)
                {
                    //throw new Exception("Es requerido el tipo de cambio para poder comprometer el importe especificado en diferente moneda.");
                    throw new WebFaultException<FundException>(
                          new FundException()
                          {
                              Codigo = "-5",
                              //Descripcion = "El monto a comprometer debe corresponder a la moneda del fondo del cliente.",
                              Descripcion = "Es requerido el tipo de cambio para poder comprometer el importe especificado en diferente moneda.",

                          }, HttpStatusCode.NotFound);
                }

                return CommitTpBalanceProcessCore(company, tpFund, true, true, dCommitBalance, currCode
                    , (string.IsNullOrEmpty(exchangeRate) || !decimal.TryParse(exchangeRate, out _)) ? 0 : decimal.Parse(exchangeRate));
            }

            catch (WebException we)
            {
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                reader = new StreamReader(we.Response.GetResponseStream());

                FundException error = JsonConvert.DeserializeObject<FundException>(reader.ReadToEnd());

                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = error.Codigo,
                         Descripcion = error.Descripcion,
                         Capa = error.Capa
                     }, httpStCode);
            }
            catch (System.Exception ex)
            {
                //throw new Exception($"[System.Exception] Message: {ex.Message}");
                throw new WebFaultException<FundException>(
                    new FundException()
                    {
                        Codigo = "-9999",
                        Descripcion = $"[System.Exception] Message: {ex.Message}",

                    }, HttpStatusCode.InternalServerError);
            }
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, oFundMethodEnum.CommitTpBalance, out requestMethod);
            //vals = new NameValueCollection();
            //if (!string.IsNullOrEmpty(id)) vals.Add("id", id);
            //if (!string.IsNullOrEmpty(commitBalance)) vals.Add("commitBalance", commitBalance);
            //if (!string.IsNullOrEmpty(currCode)) vals.Add("currCode", currCode);
            //if (!string.IsNullOrEmpty(exchangeRate)) vals.Add("exchangeRate", exchangeRate);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(new TpFund());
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

            //return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }
        public static ResponseModel<ResponseDTO> UncommitTpBalance(string id, string commitBalance, string currCode, string exchangeRate)
        {

            TpFund fundResult;
            decimal dCommitBalance;

            StreamReader reader;
            int iIdTpFund;
            decimal dExchangeRate;
            Company company;

            string idTpFund = id;

            try
            {
                if (string.IsNullOrEmpty(idTpFund) || string.IsNullOrEmpty(commitBalance) || string.IsNullOrEmpty(currCode))
                {
                    //throw new Exception("Los parámetros de entrada son obligatorios.");

                    throw new WebFaultException<FundException>(
                        new FundException()
                        {
                            Codigo = "-1",
                            Descripcion = "Los parámetros de entrada son obligatorios.",

                        }, HttpStatusCode.BadRequest);
                }
                else
                {
                    if (!int.TryParse(idTpFund, out iIdTpFund))
                    {
                        //throw new Exception("El valor IdTpFund para el fondo es inválido.");
                        throw new WebFaultException<FundException>(
                           new FundException()
                           {
                               Codigo = "-2",
                               Descripcion = "El valor IdTpFund para el fondo es inválido.",

                           }, HttpStatusCode.BadRequest);
                    }

                    if (!decimal.TryParse(commitBalance, out dCommitBalance))
                    {
                        //throw new Exception("El parámetro 'commitBalance' tiene un valor inválido.");

                        throw new WebFaultException<FundException>(
                            new FundException()
                            {
                                Codigo = "-3",
                                Descripcion = "El parámetro 'commitBalance' tiene un valor inválido.",

                            }, HttpStatusCode.BadRequest);
                    }
                }

                fundResult = TpFundDAO.GetTpFundById(iIdTpFund);
                if (fundResult == null)
                {
                    //throw new Exception($"El fondo de cliente con Id N° {iIdTpFund} no ha sido identificado.");
                    throw new WebFaultException<FundException>(
                          new FundException()
                          {
                              Codigo = "-4",
                              Descripcion = $"El fondo de cliente con Id N° {iIdTpFund} no ha sido identificado.",

                          }, HttpStatusCode.NotFound);
                }

                company = CompanyDAO.GetCompanyById(fundResult.IdCompany, true);

                if (fundResult.FundCurr != currCode && (string.IsNullOrEmpty(exchangeRate) || !decimal.TryParse(exchangeRate, out dExchangeRate)))
                {
                    //throw new Exception("Es requerido el tipo de cambio para poder comprometer el importe especificado en diferente moneda.");

                    throw new WebFaultException<FundException>(
                          new FundException()
                          {
                              Codigo = "-5",
                              //Descripcion = "El monto a comprometer debe corresponder a la moneda del fondo del cliente.",
                              Descripcion = "Es requerido el tipo de cambio para poder comprometer el importe especificado en diferente moneda.",

                          }, HttpStatusCode.NotFound);
                }
                else if (fundResult.FundCurr != currCode && currCode == company.MainCurrency)
                {
                    dCommitBalance = Useful.ConvertToForeignCurr(dCommitBalance, decimal.Parse(exchangeRate), company.NumberDecimal);
                }
                else if (fundResult.FundCurr != currCode && currCode != company.MainCurrency)
                {
                    dCommitBalance = Useful.ConvertToLocalCurr(dCommitBalance, decimal.Parse(exchangeRate), company.NumberDecimal);
                }

                return CommitTpBalanceProcessCore(company, fundResult, false, true
                    , dCommitBalance, fundResult.FundCurr, decimal.Parse(exchangeRate));
            }

            catch (WebException we)
            {
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                reader = new StreamReader(we.Response.GetResponseStream());

                FundException error = JsonConvert.DeserializeObject<FundException>(reader.ReadToEnd());

                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = error.Codigo,
                         Descripcion = error.Descripcion,
                         Capa = error.Capa
                     }, httpStCode);
            }
            catch (System.Exception ex)
            {
                //throw new Exception($"[System.Exception] Message: {ex.Message}");

                throw new WebFaultException<FundException>(
                    new FundException()
                    {
                        Codigo = "-9999",
                        Descripcion = $"[System.Exception] Message: {ex.Message}",

                    }, HttpStatusCode.InternalServerError);
            }
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, oFundMethodEnum.UncommitTpBalance, out requestMethod);
            //vals = new NameValueCollection();
            //if (!string.IsNullOrEmpty(id)) vals.Add("id", id);
            //if (!string.IsNullOrEmpty(commitBalance)) vals.Add("commitBalance", commitBalance);
            //if (!string.IsNullOrEmpty(currCode)) vals.Add("currCode", currCode);
            //if (!string.IsNullOrEmpty(exchangeRate)) vals.Add("exchangeRate", exchangeRate);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(new TpFund());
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

            //return JsonConvert.DeserializeObject<TpFund>(tramaJson);
        }




        private static ResponseModel<ResponseDTO> CommitTpBalanceProcessCore(Company company, TpFund tpFund, bool commit /*¿Comprometer? True, false*/, bool updateTpfund, decimal dCommitBalance, string currCode, decimal dExchangeRate = 0)
        {
            Currency mainCurr;
            if (tpFund == null) return null;
            mainCurr = CurrencyDAO.GetMainCurrency(tpFund.IdCompany);

            if (tpFund.FundCurr != currCode && dExchangeRate == 0)
            {
                //throw new Exception("Es requerido se especifique el tipo de cambio para poder comprometer el importe especificado en diferente moneda.");
                throw new WebFaultException<FundException>(
                    new FundException()
                    {
                        Codigo = "-40",
                        Descripcion = "Es requerido se especifique el tipo de cambio para poder comprometer el importe especificado en diferente moneda.",

                    }, HttpStatusCode.Conflict);
            }
            else if (tpFund.FundCurr != currCode && currCode == mainCurr.CurrCode)
            {
                dCommitBalance = Useful.ConvertToForeignCurr(dCommitBalance, dExchangeRate, company.NumberDecimal);
            }
            else if (tpFund.FundCurr != currCode && currCode != mainCurr.CurrCode)
            {
                dCommitBalance = Useful.ConvertToLocalCurr(dCommitBalance, dExchangeRate, company.NumberDecimal);
            }

            decimal dBalance = (tpFund.Balance.HasValue ? tpFund.Balance.Value : 0);
            decimal dCurrentCommitBalance = (tpFund.CommitBalance.HasValue ? tpFund.CommitBalance.Value : 0);

            if (dBalance < (dCurrentCommitBalance + dCommitBalance) && commit) // comprometer
            {

                //throw new Exception("La suma del actual importe comprometido y el nuevo importe por comprometer excede el máximo disponible. No es posible comprometer el importe especificado.");
                throw new WebFaultException<FundException>(
                    new FundException()
                    {
                        Codigo = "-40",
                        Descripcion = "La suma del actual importe comprometido y el nuevo importe por comprometer excede el máximo disponible. No es posible comprometer el importe especificado.",

                    }, HttpStatusCode.Conflict);
            }
            else if (dCurrentCommitBalance < dCommitBalance && !commit) // descomprometer
            {
                dCommitBalance = dCurrentCommitBalance;
            }

            if (updateTpfund)
            {
                if (commit)
                    tpFund.CommitBalance = dCurrentCommitBalance + dCommitBalance;
                else
                    tpFund.CommitBalance = dCurrentCommitBalance - dCommitBalance;

                if (tpFund.IdUpdUser == null) tpFund.IdUpdUser = 0;

                return TpFundDAO.UpdateTpFund(tpFund);
            }
            else
                return null;
        }
    }
}
