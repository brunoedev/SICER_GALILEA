using RestSharp;
using SICER.EXT.TOSCR.Libreria.Dao;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains.JournalEntriesList;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;

using SICER.EXT.TOSCR.Herramientas;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSCR.Procesos
{
    class TransferenciaEntreFondos : Useful
    {
        private string msg;

        public TransferenciaEntreFondos()
        {
            JournalEntriesList journalEntries;
            JavaScriptSerializer js;
            IRestResponse iResponse;
            string sfilter;
            TpFundTransac tpFundTransac;
            List<TpFundTransac> tpFundTransacs;
            TpFund tpFund;
            string methodName = "TransferenciaEntreFondos/TransferenciaEntreFondos";
            Exception ex;
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    if (!company.ActTpFundTransf) continue;

                    if (string.IsNullOrEmpty(company.TransacCode4))
                    {
                        ex = new Exception($"[TransferenciaEntreFondos][System.Exception] Message: No se ha especificado el código de transacción para el proceso de transferencia entre fondos en la compañía '{company.CompanyName}'. ");
                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                        continue;
                    }
                    if (company.DBType == (int)SAPbobsCOM.BoDataServerTypes.dst_HANADB)
                    {
                        using (var slc = new ServiceLayerConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw))
                        {
                            //sfilter = "?$filter=TransactionCode eq '" + company.TransacCode4 + "' and U_MSS_WRE_Migrado eq 'N'";
                            sfilter = $"?$filter=TransactionCode eq '{company.TransacCode4}' and U_SCR_MGD eq 'N'";
                            iResponse = new JournalEntryDAO(slc).GetJournalEntries(sfilter);
                            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                            {
                                ex = new Exception($"[TransferenciaEntreFondos][ServiceLayer.Exception] (GetJournalEntries) :: {new ExceptionHandler(iResponse.Content).ErrorMessage}");
                                Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                                continue;
                            }

                            js = new JavaScriptSerializer();
                            journalEntries = js.Deserialize<JournalEntriesList>(iResponse.Content);
                            int iProcesados = 0;
                            foreach (var journalEntry in journalEntries.value)
                            {
                                tpFundTransacs = new List<TpFundTransac>();
                                foreach (var line in journalEntry.JournalEntryLines)
                                {
                                    if (line.U_MSS_NROPF == null || string.IsNullOrEmpty(line.U_MSS_NROPF.ToString()))
                                    {
                                        ex = new Exception($"[TransferenciaEntreFondos] (GetTpFundByCode) Message: No se ha especificado el número/código de fondo provisional de cliente. Asiento N°  {journalEntry.JdtNum}, línea {line.Line_ID}. ");
                                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                                        continue;
                                    }

                                    var tpFundList = TpFundDAO.GetTpFunds(tpFundCode: line.U_MSS_NROPF.ToString());

                                    if (tpFundList == null || tpFundList.Count == 0)
                                    {
                                        ex = new Exception($"[TransferenciaEntreFondos] (GetTpFundByCode) Message: No se ha detectado un fondo de cliente con el código especificado ({line.U_MSS_NROPF}). Asiento N°  {journalEntry.JdtNum}. ");
                                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                                        continue;
                                    }
                                    else if (tpFundList.Count > 1)
                                    {
                                        ex = new Exception($"[TransferenciaEntreFondos] (GetTpFundByCode) Message: Se ha detectado más de un fondo de cliente con el mismo código ({line.U_MSS_NROPF}). Asiento N°  {journalEntry.JdtNum}. ");
                                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                                        continue;
                                    }

                                    tpFund = tpFundList.FirstOrDefault();

                                    if (tpFund.FundCurr.Trim() != (line.FCCurrency == null ? company.MainCurrency : line.FCCurrency.ToString()))
                                    {
                                        ex = new Exception($"[TransferenciaEntreFondos] Message: La moneda del fondo ('{tpFund.FundCurr}') es diferente a la moneda de la transacción ('{(line.FCCurrency == null ? company.MainCurrency : line.FCCurrency.ToString())}'). ");
                                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                                        continue;
                                    }

                                    tpFundTransac = new TpFundTransac()
                                    {
                                        IdCompany = tpFund.IdCompany,
                                        IdTpFund = tpFund.Id,
                                        AccountCode = line.AccountCode,
                                        TransCurr = line.FCCurrency == null ? company.MainCurrency : line.FCCurrency.ToString(),
                                        TransDate = DateTime.Now, //line.TaxDate, /*DateTime.ParseExact(, "yyyy-MM-dd", provider),*/
                                        TransRate = 0, //Revisar
                                        PaymentMethod = (int)TpFundTransPaymentMethodEnum.Ninguno,
                                        OperationCode = null,
                                        Comment = "Transferencia entre fondos",
                                        IsIntegrated = true,
                                        IntegrationDate = DateTime.Now,
                                        IntegrationCode = journalEntry.JdtNum.ToString(),
                                        IsDeleted = false,
                                    };

                                    if (line.Credit > 0 || line.FCCredit > 0)
                                    {
                                        tpFundTransac.TransType = (int)TpFundTransTypeEnum.Abono;
                                        tpFundTransac.Debit = line.Credit.Value;
                                        tpFundTransac.FCDebit = line.FCCredit.Value;
                                        tpFundTransac.Credit = 0;
                                        tpFundTransac.FCCredit = 0;
                                        tpFundTransac.TransAmnt = line.Credit.Value;
                                        tpFundTransac.FCTransAmnt = line.FCCredit.Value;
                                    }
                                    else if (line.Debit > 0 || line.FCDebit > 0)
                                    {
                                        tpFundTransac.TransType = (int)TpFundTransTypeEnum.Cargo;
                                        tpFundTransac.Debit = 0;
                                        tpFundTransac.FCDebit = 0;
                                        tpFundTransac.Credit = line.Debit.Value;
                                        tpFundTransac.FCCredit = line.FCDebit.Value;
                                        tpFundTransac.TransAmnt = line.Debit.Value;
                                        tpFundTransac.FCTransAmnt = line.FCDebit.Value;
                                    }
                                    else
                                    {
                                        continue;
                                    }

                                    tpFundTransacs.Add(tpFundTransac);
                                }

                                if (tpFundTransacs.Count < 2) continue;

                                try
                                {
                                    tpFundTransacs = TpFundTransacDAO.TransferTpFund(tpFundTransacs);
                                }
                                catch (WebException we)
                                {
                                    StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                                    js = new JavaScriptSerializer();
                                    string v = reader.ReadToEnd();
                                    SrvException error = js.Deserialize<SrvException>(reader.ReadToEnd());

                                    if (error != null)
                                    {
                                        ex = new Exception($"[TransferenciaEntreFondos][{error.Capa}.Exception] (TransferTpFund) :: {error.Descripcion}. Documento SAP N° {journalEntry.JdtNum}. ");
                                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                                    }
                                    else
                                    {
                                        ex = new Exception($"[TransferenciaEntreFondos][OSL.WCF.SERVICES.Exception] (TransferTpFund) :: Ha surgido un error durante el registro de las transferencias entre fondos :: Documento SAP N° {journalEntry.JdtNum}. ");
                                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                                    }

                                    continue;
                                }
                                catch (Exception e)
                                {
                                    Logger.LoggerInstance().LogError(e, methodName, string.Empty, Environment.MachineName, string.Empty);
                                    continue;
                                }

                                //journalEntry.U_MSS_WRE_Migrado = "Y";
                                journalEntry.U_SCR_MGD = "Y";

                                iResponse = new JournalEntryDAO(slc).UpdateJournalEntry(journalEntry);
                                if (iResponse.StatusCode != HttpStatusCode.NoContent)
                                {
                                    ex = new Exception("[TransferenciaEntreFondos][ServiceLayer.Exception] (UpdateJournalEntry) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);
                                    Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                                    continue;
                                }

                                iProcesados++;
                            }

                            msg = ("[TransferenciaEntreFondos] Asientos procesados correctamente en la compañía '" + company.CompanyName + "': " + iProcesados + " de " + journalEntries.value.Length);
                           
                        }
                    }
                    else
                    {
                        // TODO: TransferenciaEntreFondos DI API
                    }
                }
            }
            catch (System.Exception e)
            {
                Logger.LoggerInstance().LogError(e, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }
    }

    public class Rootobject
    {
        public string Capa { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }

}
