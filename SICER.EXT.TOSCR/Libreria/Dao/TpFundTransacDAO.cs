using Newtonsoft.Json;
using RestSharp;
using SICER.EXT.TOSCR.Herramientas;
using SICER.EXT.TOSCR.Libreria.DaoApi;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.DTOs;
using SICER.EXT.TOSCR.Libreria.Enums.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.UriColl;
using SICER.EXT.TOSCR.Libreria.Exception;
using SICER.EXT.TOSCR.Libreria.Helpers;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceModel.Web;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Dao
{
    public static class TpFundTransacDAO
    {
        //public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, oFundMethodEnum method, out string requestMethod)
        //{

        //    baseAddress = oFunds.GetUriBaseAddress();
        //    t = oFunds.GetMethodTemplate(method, out requestMethod);
        //}

        //public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bTpFundTransacMethodEnum method, out string requestMethod)
        //{

        //    baseAddress = bTpFundTransac.GetUriBaseAddress();
        //    t = bTpFundTransac.GetMethodTemplate(method, out requestMethod);
        //}

        public static TpFundTransac RegisterTpFundTransac(TpFundTransac tpFundTransac)
        {

            TpFundTransac tpFCreated = null;
            Company company;
            TpFund tpFund;
            decimal transRate = 0;
            try
            {
                if (HasValidValues(ref tpFundTransac, out TpFundTransTypeEnum transacType, out TpFundTransSubTypeEnum transacSubType))
                {
                    company = CompanyDAO.GetCompanyById(tpFundTransac.IdCompany, true);
                    tpFund = TpFundDAO.GetTpFundById(tpFundTransac.IdTpFund, true);
                    tpFund.IdUpdUser = tpFundTransac.IdCreaUser;

                    if (tpFund.FundCurr != tpFundTransac.TransCurr
                        && (!tpFundTransac.TransRate.HasValue || tpFundTransac.TransRate.Value == 0))
                    {
                        //var key = GenerateKeyCredentials(company);
                        //var SAPCredentials = CompanyDAO.GetCompanySAPCredentials(company.Id, key);

                        using (var slc = new ServiceLayerConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw))
                        {
                            transRate = GetCurrencyRate(slc
                                        , tpFundTransac.TransCurr == company.MainCurrency ? tpFund.FundCurr : tpFundTransac.TransCurr
                                        , tpFundTransac.TransDate);
                        }
                    }
                    else
                    {
                        transRate = (tpFundTransac.TransRate ?? 0);
                    }

                    if (transacType == TpFundTransTypeEnum.Cargo && transacSubType == TpFundTransSubTypeEnum.Devolución)
                    {
                        //Para comprometer definitivamente:
                        CommitTpBalanceProcessCore(company, tpFund, true, true
                                            , (company.MainCurrency == tpFundTransac.TransCurr ? tpFundTransac.TransAmnt : tpFundTransac.FCTransAmnt)
                                            , tpFundTransac.TransCurr
                                            , transRate);
                    }

                    SetDefaultValues(company, ref tpFundTransac, tpFund, transRate);

                    tpFCreated = TpFundTransacDAO.CreateTpFundTransac(tpFundTransac);
                }

                return tpFCreated;
            }

            catch (WebException we)
            {
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());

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
            ////NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, oFundMethodEnum.RegistrerTpFundTransac, out requestMethod);
            //candidate = new Uri($"{baseAddress}tpFund/transac");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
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

            //return JsonConvert.DeserializeObject<TpFundTransac>(tramaJson);

        }

        public static List<TpFundTransac> GetTpFundTransactions(string idCompany = "", string idTpFund = "", string operationCode = "", string integrationCode = "")
        {

            List<TpFundTransac> tpFundTransac = new List<TpFundTransac>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<TpFundTransac, object>()
                   .ResponseDataGet($"{uriBase}/api/TpFundTransac/Search?IdCompany={idCompany}&IdTpFund={idTpFund}&OperationCode={operationCode}&IntegrationCode={integrationCode}");

                if (response.IsValid)
                {
                    tpFundTransac.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            return tpFundTransac;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.GetTpFundTransacs, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("idCompany", idCompany);
            //vals.Add("idTpFund", idTpFund);
            //vals.Add("operationCode", operationCode);
            //vals.Add("integrationCode", integrationCode);

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<List<TpFundTransac>>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> UpdateTpFundTransac(TpFundTransac tpFundTransac)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, TpFundTransac>()
                .ResponseDataPut($"{uriBase}/api/TpFundTransac", tpFundTransac);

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
            }

            return result;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;

            //GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.UpdateTpFundTransac, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFundTransac");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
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

            //return JsonConvert.DeserializeObject<TpFundTransac>(tramaJson);

        }

        public static void DeleteFundTransac(TpFundTransac tpFundTransac)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var deltpFundTransac = new DeleteModel()
            {
                id = tpFundTransac.Id,
                idUpdUser = tpFundTransac.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}/api/TpFundTransac", deltpFundTransac);

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.DeleteTpFundTransac, out requestMethod);

            //candidate = new Uri($"{baseAddress}TpFundTransac");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }



        public static List<TpFundTransac> GetPendentsTpFundTransactions(int iIdCompany)
        {

            List<TpFundTransac> tpFundTransac = new List<TpFundTransac>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<TpFundTransac, object>()
                   .ResponseDataGet($"{uriBase}/api/TpFundTransac/GetPendentsTpFundTransactions?idCompany={iIdCompany}");

                if (response.IsValid)
                {
                    tpFundTransac.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            return tpFundTransac;

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.GetPendentsTpFundTransactions, out requestMethod);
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

            //return JsonConvert.DeserializeObject<List<TpFundTransac>>(tramaJson);
        }

        public static TpFundTransac CreateTpFundTransac(TpFundTransac tpFundTransac)
        {
            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, TpFundTransac>()
                                        .ResponseDataPost($"{uriBase}/api/TpFundTransac", tpFundTransac);

            if ((result?.IsValid ?? false) == false)
            {
                tpFundTransac = new TpFundTransac();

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
            else
            {
                tpFundTransac.Id = result.Entity.Id;
            }

            return tpFundTransac;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;

            //GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.CreateTpFundTransac, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFundTransac");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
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

            //return JsonConvert.DeserializeObject<TpFundTransac>(tramaJson);

        }

        public static ResponseModel<ResponseDTO> UpdateTpFundTransDet(TpFundTransDet tDet)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, TpFundTransDet>()
                .ResponseDataPut($"{uriBase}/api/TpFundTransDet", tDet);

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

            //GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.UpdateTpFundTransDet, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFundTransDet");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tDet);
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

            //return JsonConvert.DeserializeObject<TpFundTransac>(tramaJson);

        }

        public static ResponseModel<ResponseDTO> CreateTpFundTransDet(TpFundTransDet tDet)
        {

            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, TpFundTransDet>()
                                        .ResponseDataPost($"{uriBase}/api/TpFundTransDet", tDet);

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

            //GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.CreateTpFundTransDet, out requestMethod);
            //candidate = new Uri($"{baseAddress}TpFundTransDet");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tDet);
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

            //return JsonConvert.DeserializeObject<TpFundTransDet>(tramaJson);

        }

        public static void DeleteTpFundTransDet(TpFundTransDet tDet)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var deltpFundTransacDet = new DeleteModel()
            {
                id = tDet.Id,
                idUpdUser = tDet.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}/api/TpFundTransDet", deltpFundTransacDet);

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bTpFundTransacMethodEnum.DeleteTpFundTransDet, out requestMethod);

            //candidate = new Uri($"{baseAddress}TpFundTransDet");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(tDet);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }

        public static List<TpFundTransac> TransferTpFund(List<TpFundTransac> transacList)
        {

                Company company;
                TpFund tpFund;
                TpFund newTpFund = null;
                BPartner bPartner;
                Policy policy;

                StreamReader reader;
                JournalEntries journalEntry;
                JournalEntryLines journalEntryLine;
                List<JournalEntryLines> journalEntryLines;
                string acctCode = string.Empty;
                bool IsTransfeOfFunds;
                bool AreDifferentCurrencies;
                bool flag;
                List<TpFundTransac> TpFundTransacToCreateList;

                List<JournalEntryLines> tempJournalEntrieslinesList;
                string GLGainXdif, GLLossXdif;
                //TpFundTransac item;
                try
                {
                    if (transacList == null || transacList.Count != 2)
                    {
                        throw new WebFaultException<FundException>(
                         new FundException()
                         {
                             Codigo = "-11",
                             Descripcion = "El parámetro de entrada es nulo o inválido.",

                         }, HttpStatusCode.BadRequest);
                    }
                    else
                    {
                        if (transacList.Count == 0) return transacList;

                        TpFundTransacToCreateList = new List<TpFundTransac>();
                        flag = true;
                        IsTransfeOfFunds = false;

                        AreDifferentCurrencies = (from t in transacList
                                                  group t by t.TransCurr).ToList().Count > 1;

                        company = CompanyDAO.GetCompanyById(transacList.FirstOrDefault().IdCompany, true);
                        foreach (var it in transacList)
                        {
                            var transac = it;
                            if (HasValidValues(ref transac, out TpFundTransTypeEnum transacType, out TpFundTransSubTypeEnum transacSubType))
                            {
                                if (transacSubType != TpFundTransSubTypeEnum.Transferencia_de_fondo
                                    && transacSubType != TpFundTransSubTypeEnum.Transferencia_entre_fondos)
                                {
                                    throw new WebFaultException<FundException>(
                                        new FundException()
                                        {
                                            Codigo = "-19",
                                            Descripcion = "El subtipo de transacción no corresponde al método convocado.",

                                        }, HttpStatusCode.BadRequest);
                                }

                                if (flag && (transac.Debit + transac.FCDebit) == 0 && (transac.Credit + transac.FCCredit) > 0) // Significa que es el fondo que disminuirá
                                {
                                    // Obtener el fondo a disminuir y validar si tiene saldo disponible no comprometido. 
                                    tpFund = TpFundDAO.GetTpFundById(transac.IdTpFund, true);
                                    // Recuperamos su política para obtener la cuenta asociada
                                    policy = PolicyDAO.GetPolicyById(tpFund.IdPolicy, true);

                                    if (string.IsNullOrEmpty(policy.AcctCode))
                                        throw new WebFaultException<FundException>(
                                              new FundException()
                                              {
                                                  Codigo = "-6",
                                                  Descripcion = "La política del fondo no tiene una cuenta válida especificada.",

                                              }, HttpStatusCode.BadRequest);

                                    acctCode = policy.AcctCode;

                                    // Recuperamos el valor de la transferencia según si la moneda de la transferencia es igual a la moneda principal (en ME o MN)
                                    decimal transAmnt = company.MainCurrency == transac.TransCurr ? transac.TransAmnt : transac.FCTransAmnt;

                                    if (tpFund.FundCurr == transac.TransCurr) // Si la transferencia se hace en el mismo tipo de moneda del fondo...
                                    {
                                        // tpfund.Balance y tpfund.CommitBalance siempre estarán en la moneda del fondo. 
                                        if ((tpFund.Balance - (tpFund.CommitBalance ?? 0)) < transAmnt)
                                        {
                                            throw new WebFaultException<FundException>(
                                               new FundException()
                                               {
                                                   Codigo = "-7",
                                                   Descripcion = "El fondo especificado no dispone de suficiente saldo disponible -no comprometido- para esta operación (Balance, CommitBalance).",

                                               }, HttpStatusCode.BadRequest);
                                        }
                                    }

                                    flag = false;
                                }

                                tpFund = (transac.IdTpFund == 0 || transac.IdTpFund == -1) ? null : TpFundDAO.GetTpFundById(transac.IdTpFund);
                                if (tpFund == null) // Validamos si el fondo que aumentará su saldo existe: 
                                                    //Si no existe la operación será considerada como "Transferencia de fondo". De lo contrario, será "Transferencia entre fondos" (entre fondos ya existentes)
                                {
                                    tpFund = transac.TpFund;
                                    bPartner = tpFund.BPartner ?? BPartnerDAO.GetBPartnerById(tpFund.IdBPartner, true);

                                    if (tpFund.FundCurr != transac.TransCurr)
                                    {
                                        throw new WebFaultException<FundException>(
                                            new FundException()
                                            {
                                                Codigo = "-14",
                                                Descripcion = "La moneda de la transferencia difiere de la moneda del fondo especificado.",

                                            }, HttpStatusCode.BadRequest);
                                    }

                                    tpFund.Id = 0;
                                    tpFund.TpFundName = $"{bPartner.CardName} {tpFund.OrderCode} {tpFund.EmployName}";
                                    tpFund.Comments = "Creado a partir de una transferencia de fondos.";

                                    if (HasValidValues(tpFund))
                                    {
                                        tpFund = newTpFund = TpFundDAO.CreateTpFund(tpFund);
                                        transac.TpFund = null;
                                        transac.IdTpFund = tpFund.Id;
                                    }

                                    IsTransfeOfFunds = true;
                                }
                                else
                                {
                                    if (tpFund.FundCurr != transac.TransCurr)
                                    {
                                        throw new WebFaultException<FundException>(
                                            new FundException()
                                            {
                                                Codigo = "-14",
                                                Descripcion = "La moneda de la transferencia difiere de la moneda del fondo especificado.",

                                            }, HttpStatusCode.BadRequest);
                                    }
                                }

                                TpFundTransacToCreateList.Add(transac);
                            }
                        }

                        if (IsTransfeOfFunds && !AreDifferentCurrencies)
                        {
                            var key = GenerateKeyCredentials(company);
                            var SAPCredentials = CompanyDAO.GetCompanySAPCredentials(company.Id, key);

                            using (var slc = new ServiceLayerConnection(SAPCredentials.SAPdbName, SAPCredentials.SAPdbUser, SAPCredentials.SAPdbPassw))
                            {
                                journalEntryLines = new List<JournalEntryLines>();

                                foreach (var item in transacList)
                                {
                                    tpFund = item.TpFund ?? TpFundDAO.GetTpFundById(item.IdTpFund, true);
                                    bPartner = tpFund.BPartner ?? BPartnerDAO.GetBPartnerById(tpFund.IdBPartner, true);
                                    journalEntryLine = new JournalEntryLines()
                                    {
                                        AccountCode = acctCode,
                                        ShortName = bPartner.CardCode,
                                        FCCurrency = company.MainCurrency == item.TransCurr ? null : item.TransCurr,

                                        #region IMPORTANTE:
                                        // En SAP, la lógica en inversa a como es en SICER: Si en SICER el fondo del cliente aumenta, en SAP esto significa que la deuda para con el cliente, disminuye.
                                        Credit = item.Debit == 0 && item.FCDebit != 0 ? Useful.ConvertToLocalCurr(item.FCDebit, item.TransRate, company.NumberDecimal) : item.Debit,
                                        FCCredit = item.FCDebit,
                                        Debit = item.Credit == 0 && item.FCCredit != 0 ? Useful.ConvertToLocalCurr(item.FCCredit, item.TransRate, company.NumberDecimal) : item.Credit,
                                        FCDebit = item.FCCredit,

                                        #endregion

                                        TaxDate = DateTime.Today,
                                        DueDate = DateTime.Today,
                                        Reference1 = tpFund.TpFundCode,
                                        Reference2 = bPartner.CardName,
                                        AdditionalReference = bPartner.CardCode,

                                        U_MSS_NROS = $"{tpFund.OrderCode}-{tpFund.OrderName}",
                                        U_MSS_ABOR = tpFund.EmployName,
                                        U_MSS_CDSN = bPartner.CardCode,
                                        U_MSS_NROPF = tpFund.TpFundCode,
                                    };
                                    journalEntryLines.Add(journalEntryLine);
                                }

                                journalEntry = new JournalEntries()
                                {
                                    ReferenceDate = DateTime.Today,
                                    TaxDate = DateTime.Today,
                                    DueDate = DateTime.Today,
                                    TransactionCode = company.TransacCode1, /*"STDF",*/
                                    JournalEntryLines = journalEntryLines
                                };

                                CreateJournalEntry(journalEntry, slc);
                            }
                        }
                        else if (IsTransfeOfFunds && AreDifferentCurrencies)
                        {
                            var key = GenerateKeyCredentials(company);
                            var SAPCredentials = CompanyDAO.GetCompanySAPCredentials(company.Id, key);

                            using (var slc = new ServiceLayerConnection(SAPCredentials.SAPdbName, SAPCredentials.SAPdbUser, SAPCredentials.SAPdbPassw))
                            {
                                // Generamos los asiento de transferencia de fondo en SAP 
                                var amountInLocalCurrency = (from tl in transacList
                                                             where tl.TransCurr == company.MainCurrency
                                                             select (tl.Debit + tl.Credit)).FirstOrDefault();

                                tempJournalEntrieslinesList = new List<JournalEntryLines>();
                                foreach (var item in transacList)
                                {
                                    tpFund = item.TpFund ?? TpFundDAO.GetTpFundById(item.IdTpFund, true);
                                    bPartner = tpFund.BPartner ?? BPartnerDAO.GetBPartnerById(tpFund.IdBPartner, true);

                                    // Recuperamos su política para obtener la cuenta asociada
                                    policy = PolicyDAO.GetPolicyById(tpFund.IdPolicy, true);

                                    if (string.IsNullOrEmpty(policy.AcctCode))
                                        throw new WebFaultException<FundException>(
                                              new FundException()
                                              {
                                                  Codigo = "-6",
                                                  Descripcion = "La política del fondo no tiene una cuenta válida especificada.",

                                              }, HttpStatusCode.BadRequest);

                                    if (policy.Currency != item.TransCurr)
                                        throw new WebFaultException<FundException>(
                                              new FundException()
                                              {
                                                  Codigo = "-17",
                                                  Descripcion = "La moneda de la política del fondo no coincide con la moneda del fondo, por ende tampoco con la moneda de la transacción.",

                                              }, HttpStatusCode.BadRequest);

                                    if (string.IsNullOrEmpty(company.DefTempAccount))
                                    {
                                        throw new WebFaultException<FundException>(
                                              new FundException()
                                              {
                                                  Codigo = "-18",
                                                  Descripcion = "No se ha especificado la cuenta transitoria para las operaciones de transferencia en diferente moneda. (Company.DefTempAccount)",

                                              }, HttpStatusCode.BadRequest);
                                    }

                                    acctCode = policy.AcctCode;

                                    journalEntryLines = new List<JournalEntryLines>();

                                    journalEntryLine = new JournalEntryLines();
                                    journalEntryLine.AccountCode = acctCode;
                                    journalEntryLine.ShortName = bPartner.CardCode;
                                    journalEntryLine.FCCurrency = company.MainCurrency == item.TransCurr ? null : item.TransCurr;
                                    journalEntryLine.Debit = item.Debit == 0 && item.FCDebit != 0 ? amountInLocalCurrency : item.Debit;
                                    journalEntryLine.FCDebit = item.FCDebit;
                                    journalEntryLine.Credit = item.Credit == 0 && item.FCCredit != 0 ? amountInLocalCurrency : item.Credit;
                                    journalEntryLine.FCCredit = item.FCCredit;
                                    journalEntryLine.TaxDate = DateTime.Today;
                                    journalEntryLine.DueDate = DateTime.Today;
                                    journalEntryLine.U_MSS_NROS = tpFund.OrderCode;
                                    journalEntryLine.U_MSS_ABOR = tpFund.EmployName;
                                    journalEntryLine.U_MSS_CDSN = bPartner.CardCode;

                                    journalEntryLines.Add(journalEntryLine);
                                    tempJournalEntrieslinesList.Add(journalEntryLine);


                                    journalEntryLine = new JournalEntryLines();
                                    journalEntryLine.AccountCode = company.DefTempAccount /*"46997019"*/;
                                    journalEntryLine.ShortName = null;
                                    journalEntryLine.FCCurrency = company.MainCurrency == item.TransCurr ? null : item.TransCurr;
                                    journalEntryLine.Debit = item.Credit == 0 && item.FCCredit != 0 ? amountInLocalCurrency : item.Credit;
                                    journalEntryLine.FCDebit = item.FCCredit;
                                    journalEntryLine.Credit = item.Debit == 0 && item.FCDebit != 0 ? amountInLocalCurrency : item.Debit;
                                    journalEntryLine.FCCredit = item.FCDebit;
                                    journalEntryLine.TaxDate = DateTime.Today;
                                    journalEntryLine.DueDate = DateTime.Today;

                                    journalEntryLines.Add(journalEntryLine);
                                    tempJournalEntrieslinesList.Add(journalEntryLine);

                                    journalEntry = new JournalEntries()
                                    {
                                        ReferenceDate = DateTime.Today,
                                        TaxDate = DateTime.Today,
                                        DueDate = DateTime.Today,
                                        TransactionCode = company.TransacCode1/*"STDF"*/,
                                        JournalEntryLines = journalEntryLines
                                    };

                                    CreateJournalEntry(journalEntry, slc);
                                }

                                
                                var data = PeriodsCategoryDAO.get(company.SAPdbName);
                                if (data.Count > 0)
                                {
                                    GLGainXdif = data[0].GLGainXdif;
                                    GLLossXdif = data[0].GLLossXdif;
                                }
                                else
                                {
                                    GLGainXdif = "";
                                    GLLossXdif = "";
                                }

                                

                                bool isDebit = false;
                                var jel = (from l in tempJournalEntrieslinesList
                                           where l.ShortName == null
                                             && (l.FCDebit + l.FCCredit) != 0
                                           select l).FirstOrDefault();
                                var fC = (from l in transacList
                                          where l.TransCurr != company.MainCurrency
                                          select l.TransCurr).FirstOrDefault();
                                var FCAmount = (from l in tempJournalEntrieslinesList
                                                where l.ShortName == null
                                                && (l.FCDebit + l.FCCredit) != 0
                                                select (l.FCDebit + l.FCCredit)).FirstOrDefault();

                                if (jel != null && jel.FCDebit > 0)
                                {
                                    isDebit = true;
                                }

                                flag = false;

                                journalEntryLines = new List<JournalEntryLines>();
                                for (int i = 0; i < 2; i++)
                                {
                                    journalEntryLine = new JournalEntryLines();
                                    journalEntryLine.AccountCode = !flag ? (isDebit ? GLLossXdif : GLGainXdif) : company.DefTempAccount /*"46997019"*/;
                                    journalEntryLine.ShortName = null;
                                    journalEntryLine.FCCurrency = fC;
                                    journalEntryLine.Debit = 0;
                                    journalEntryLine.FCDebit = !flag && isDebit ? FCAmount : 0;
                                    journalEntryLine.Credit = 0;
                                    journalEntryLine.FCCredit = !flag && isDebit ? 0 : FCAmount;
                                    journalEntryLine.TaxDate = DateTime.Today;
                                    journalEntryLine.DueDate = DateTime.Today;

                                    journalEntryLines.Add(journalEntryLine);
                                    flag = true;
                                }

                                journalEntry = new JournalEntries()
                                {
                                    ReferenceDate = DateTime.Today,
                                    TaxDate = DateTime.Today,
                                    DueDate = DateTime.Today,
                                    JournalEntryLines = journalEntryLines
                                };

                                CreateJournalEntry(journalEntry, slc);
                            }
                        }

                        //Si los asientos se crearon exitosamente, creamos las transferencias en SICER:
                        foreach (var item in TpFundTransacToCreateList)
                        {
                            TpFundTransacDAO.CreateTpFundTransac(item);
                        }

                        return transacList;
                    }
                }
                catch (WebFaultException<FundException>)
                {
                    if (newTpFund != null)
                    {
                        TpFundDAO.DeleteTpFund(newTpFund);
                    }
                    throw;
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

            //GetUriTemp(out baseAddress, out t, oFundMethodEnum.TransferTpFund, out requestMethod);
            //candidate = new Uri($"{baseAddress}tpFund/transfer");
            //tm = t.Match(baseAddress, candidate);

            //var js = new JavaScriptSerializer();
            //string postData = js.Serialize(tpFundTransacs);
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

            //return JsonConvert.DeserializeObject<List<TpFundTransac>>(tramaJson);

        }


        private static bool HasValidValues(ref TpFundTransac ft, out TpFundTransTypeEnum transacType, out TpFundTransSubTypeEnum transacSubType)
        {
            Company company;
            if (ft == null)
            {
                //throw new Exception("El parámetro de tipo 'TpFundTransac' proporcionado es inválido.");

                throw new WebFaultException<FundException>(
                new FundException()
                    {
                        Codigo = "-3",
                        Descripcion = "El parámetro de tipo 'TpFundTransac' proporcionado es inválido.",

                        }, HttpStatusCode.Conflict);
                    }
            else
            {
                if (string.IsNullOrEmpty(ft.IdCompany.ToString()) || ft.IdCompany <= 0)
                {
                    //throw new Exception("Es requerido el ID de la compañia (IdCompany).");

                    throw new WebFaultException<FundException>(
                        new FundException()
                        {
                            Codigo = "-3",
                            Descripcion = "Es requerido el ID de la compañia (IdCompany).",

                        }, HttpStatusCode.Conflict);

                }
                if (string.IsNullOrEmpty(ft.IdTpFund.ToString()))
                {
                    //throw new Exception("El ID de fondo es requerido (IdTpFund).");

                    throw new WebFaultException<FundException>(
                        new FundException()
                        {
                            Codigo = "-3",
                            Descripcion = "El ID de fondo es requerido (IdTpFund).",

                        }, HttpStatusCode.Conflict);
                }

                if (ft.TransDate.Date == DateTime.MinValue.Date)
                {

                    //throw new Exception("No se ha especificado la fecha de la transacción o la fecha es inválida.");

                    throw new WebFaultException<FundException>(
                       new FundException()
                       {
                           Codigo = "-4",
                           Descripcion = "No se ha especificado la fecha de la transacción o la fecha es inválida.",

                       }, HttpStatusCode.Conflict);
                }

                company = CompanyDAO.GetCompanyById(ft.IdCompany, true);

                if (!company.ActPaymntAssess)
                {
                    if (string.IsNullOrEmpty(ft.AccountCode))
                    {
                        //throw new Exception("No se ha especificado la cuenta contable de banco propio para esta transacción.");

                        throw new WebFaultException<FundException>(
                          new FundException()
                          {
                              Codigo = "-19",
                              Descripcion = "No se ha especificado la cuenta contable de banco propio para esta transacción.",

                          }, HttpStatusCode.Conflict);
                    }
                    
                }

                if ((ft.TransRate ?? 0) == 0 && ft.TransCurr != company.MainCurrency)
                {
                    //throw new Exception("Es requerido el tipo de cambio cuando la moneda de la transacción es diferente a la moneda principal del sistema (TransRate).");

                    throw new WebFaultException<FundException>(
                        new FundException()
                        {
                            Codigo = "-1",
                            Descripcion = "Es requerido el tipo de cambio cuando la moneda de la transacción es diferente a la moneda principal del sistema (TransRate).",

                        }, HttpStatusCode.Conflict);
                }

                if (ft.TransAmnt + ft.FCTransAmnt == 0)
                {

                    //throw new Exception("El importe de la transacción no puede ser cero (TransAmnt, FCTransAmnt).");

                    throw new WebFaultException<FundException>(
                       new FundException()
                       {
                           Codigo = "-4",
                           Descripcion = "El importe de la transacción no puede ser cero (TransAmnt, FCTransAmnt).",

                       }, HttpStatusCode.Conflict);
                }
                switch ((TpFundTransTypeEnum)ft.TransType)
                {
                    case TpFundTransTypeEnum.Abono:
                        ft.Debit = ft.TransAmnt;
                        ft.FCDebit = ft.FCTransAmnt;
                        ft.Credit = 0;
                        ft.FCCredit = 0;
                        break;
                    case TpFundTransTypeEnum.Cargo:
                        ft.Credit = ft.TransAmnt;
                        ft.FCCredit = ft.FCTransAmnt;
                        ft.Debit = 0;
                        ft.FCDebit = 0;
                        break;
                    default:

                        //throw new Exception("El tipo de transacción especificado es inválido o no existe (TransType).");

                        throw new WebFaultException<FundException>(
                            new FundException()
                            {
                                Codigo = "-15",
                                Descripcion = "El tipo de transacción especificado es inválido o no existe (TransType).",

                            }, HttpStatusCode.Conflict);
                }
                transacType = (TpFundTransTypeEnum)ft.TransType;

                switch ((TpFundTransSubTypeEnum)ft.TransSubType)
                {
                    case TpFundTransSubTypeEnum.Ninguno:
                    case TpFundTransSubTypeEnum.Transferencia_de_fondo:
                    case TpFundTransSubTypeEnum.Transferencia_entre_fondos:
                        break;
                    case TpFundTransSubTypeEnum.Apertura:
                        if (transacType != TpFundTransTypeEnum.Abono)
                        {
                            //throw new Exception("El subtipo de transacción especificado no corresponde con el tipo de transacción (TransSubType).");

                            throw new WebFaultException<FundException>(
                              new FundException()
                              {
                                  Codigo = "-18",
                                  Descripcion = "El subtipo de transacción especificado no corresponde con el tipo de transacción (TransSubType).",

                              }, HttpStatusCode.Conflict);
                        }
                        break;
                    case TpFundTransSubTypeEnum.Devolución:
                    case TpFundTransSubTypeEnum.Compensación:
                    case TpFundTransSubTypeEnum.Gastos_de_clientes:
                    case TpFundTransSubTypeEnum.Clausura:
                        if (transacType != TpFundTransTypeEnum.Cargo)
                        {
                            //throw new Exception("El subtipo de transacción especificado no corresponde con el tipo de transacción (TransSubType).");

                            throw new WebFaultException<FundException>(
                              new FundException()
                              {
                                  Codigo = "-18",
                                  Descripcion = "El subtipo de transacción especificado no corresponde con el tipo de transacción (TransSubType).",

                              }, HttpStatusCode.Conflict);
                        };
                        break;
                    default:
                        //throw new Exception("El subtipo de transacción es inválido o no existe (TransSubType).");

                        throw new WebFaultException<FundException>(
                          new FundException()
                          {
                              Codigo = "-16",
                              Descripcion = "El subtipo de transacción es inválido o no existe (TransSubType).",

                          }, HttpStatusCode.Conflict);
                }
                transacSubType = (TpFundTransSubTypeEnum)ft.TransSubType;
            }
            return true;
        }

        private static decimal GetCurrencyRate(ServiceLayerConnection slc, string currCode, DateTime transDate)
        {
            decimal dRate = 1;
            var obj = new CurrencyRate()
            {
                Currency = currCode,
                Date = transDate.ToString("yyyyMMdd")
            };
            var iResponse = new CurrencyRateDAO(slc).GetCurrencyRate(obj);
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                //throw new Exception($"[ServiceLayer.Exception] (GetCurrencyRate) Message: {new ExceptionHandler(iResponse.Content).ErrorMessage}");

                throw new WebFaultException<FundException>(
                 new FundException()
                 {
                     Codigo = "-9998",
                     Descripcion =
                         $"[ServiceLayer.Exception] (GetCurrencyRate) Message: {new ExceptionHandler(iResponse.Content).ErrorMessage}",

                 }, HttpStatusCode.InternalServerError);
            }

            if (!decimal.TryParse(iResponse.Content, out dRate))
            {
                //throw new Exception("[ServiceLayer.Exception] (GetCurrencyRate) Message: No se ha podido obtener el tipo de cambio.");

                throw new WebFaultException<FundException>(
                 new FundException()
                 {
                     Codigo = "-9999",
                     Descripcion = "[ServiceLayer.Exception] (GetCurrencyRate) Message: No se ha podido obtener el tipo de cambio.",

                 }, HttpStatusCode.InternalServerError);
            }

            return dRate;
        }

        private static void SetDefaultValues(Company company, ref TpFundTransac tpFundTransac, TpFund tpFund, decimal transRate = 0)
        {
            if (tpFund.FundCurr != tpFundTransac.TransCurr && tpFundTransac.TransCurr == company.MainCurrency && tpFundTransac.FCTransAmnt == 0)
            {
                tpFundTransac.FCTransAmnt = Useful.ConvertToForeignCurr(tpFundTransac.TransAmnt, transRate, company.NumberDecimal);
            }
            else if (tpFund.FundCurr != tpFundTransac.TransCurr && tpFundTransac.TransCurr != company.MainCurrency && tpFundTransac.TransAmnt == 0)
            {
                tpFundTransac.TransAmnt = Useful.ConvertToLocalCurr(tpFundTransac.FCTransAmnt, transRate, company.NumberDecimal);
            }

            tpFundTransac.TransRate = (tpFundTransac.TransRate ?? 0) == 0 ? transRate : tpFundTransac.TransRate;

            if (tpFundTransac.CreatedAt.Date == DateTime.MinValue.Date)
            {
                tpFundTransac.CreatedAt = DateTime.Now;
            }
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
                          Codigo = "-5",
                          //Descripcion = "El monto a comprometer debe corresponder a la moneda del fondo del cliente.",
                          Descripcion = "Es requerido se especifique el tipo de cambio para poder comprometer el importe especificado en diferente moneda.",

                      }, HttpStatusCode.NotFound);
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

        private static bool HasValidValues(TpFund tpFund)
        {
            if (tpFund == null)
            {
                throw new WebFaultException<FundException>(
                       new FundException()
                       {
                           Codigo = "-1",
                           Descripcion = $"El objeto {nameof(TpFund)} proporcionado no puede ser nulo.",

                       }, HttpStatusCode.BadRequest);
            }
            else
            {
                if (tpFund.IdPolicy <= 0)
                {
                    throw new WebFaultException<FundException>(
                        new FundException()
                        {
                            Codigo = "-1",
                            Descripcion = "Es requerido que el fondo se asocie a una política de fondo.",

                        }, HttpStatusCode.Conflict);
                }
                if (string.IsNullOrEmpty(tpFund.TpFundName))
                {
                    throw new WebFaultException<FundException>(
                        new FundException()
                        {
                            Codigo = "-1",
                            Descripcion = "Es requerido un nombre para el fondo.",

                        }, HttpStatusCode.Conflict);
                }
                if (tpFund.IdBPartner <= 0)
                {
                    BPartner bPartner = tpFund.BPartner;
                    if (bPartner == null)
                    {
                        throw new WebFaultException<FundException>(
                            new FundException()
                            {
                                Codigo = "-1",
                                Descripcion = "Es requerido se especifique los datos del socio de negocio (bPartner).",

                            }, HttpStatusCode.Conflict);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(bPartner.CardCode))
                        {
                            throw new WebFaultException<FundException>(
                                 new FundException()
                                 {
                                     Codigo = "-1",
                                     Descripcion = "Es requerido se especifique el código del socio de negocio (bPartner.CardCode).",

                                 }, HttpStatusCode.Conflict);

                        }
                        if (string.IsNullOrEmpty(bPartner.CardName))
                        {
                            throw new WebFaultException<FundException>(
                                 new FundException()
                                 {
                                     Codigo = "-1",
                                     Descripcion = "Es requerido se especifique el nombre del socio de negocio (bPartner.CardName).",

                                 }, HttpStatusCode.Conflict);
                        }
                    }
                }

                #region Validaciones personalizadas

                if (string.IsNullOrEmpty(tpFund.OrderCode) && tpFund.TpFundType == (int)TpFundTypeEnums.Caja_chica)
                {
                    throw new WebFaultException<FundException>(
                         new FundException()
                         {
                             Codigo = "-1",
                             Descripcion = "Es requerido se especifique el código de encargo u orden de trabajo (tpFund.OrderCode).",

                         }, HttpStatusCode.Conflict);
                }
                if (string.IsNullOrEmpty(tpFund.EmployName))
                {
                    throw new WebFaultException<FundException>(
                         new FundException()
                         {
                             Codigo = "-1",
                             Descripcion = "Es requerido se especifique el nombre del empleado (tpFund.EmployName).",

                         }, HttpStatusCode.Conflict);
                }
                //if (string.IsNullOrEmpty(tpFund.EmployEmail))
                //{
                //    throw new WebFaultException<FundException>(
                //         new FundException()
                //         {
                //             Codigo = "-1",
                //             Descripcion = "Es requerido se especifique el correo electrónico del abogado encargado (tpFund.EmployEmail).",

                //         }, HttpStatusCode.Conflict);
                //}

                #endregion
            }
            return true;
        }

        private static void CreateJournalEntry(JournalEntries journalEntry, ServiceLayerConnection slc)
        {
            IRestResponse iResponse;
            int times = 2;
            while (times != 0)
            {
                try
                {
                    //var json = JsonConvert.SerializeObject(journalEntry
                    //      , Formatting.None
                    //      , new JsonSerializerSettings
                    //      {
                    //          NullValueHandling = NullValueHandling.Ignore
                    //      });

                    iResponse = new JournalEntryDAO(slc).CreateJournalEntry(journalEntry);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                    {
                        throw new WebFaultException<FundException>(
                              new FundException()
                              {
                                  Codigo = "-10",
                                  Descripcion =
                                      $"[ServiceLayer.Exception] (CreateJournalEntry) Message: {new ExceptionHandler(iResponse.Content).ErrorMessage}",

                              }, HttpStatusCode.InternalServerError);
                    }
                    break;
                }
                catch (WebFaultException<System.Exception>)
                {
                    times--;
                }
                catch (System.Exception)
                {
                    throw;
                }
            }
        }

        #region Private Methods

        public static string GenerateKeyCredentials(Company company)
        {
            return SecurityHelper.ComputeSha256Hash(
                $"{company.CompanyName}{company.CompanyCod}{company.Id}SICER.PWA2020/02/26 15:19");
        }

        #endregion
    }
}
