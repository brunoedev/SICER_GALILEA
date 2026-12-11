using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSCR.Libreria.Dao;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.Others;
using SICER.EXT.TOSCR.Libreria.Extensions;
using SICER.EXT.TOSCR.Libreria.Helpers;
using SICER.EXT.TOSCR.Libreria.Models;
using SICER.EXT.TOSCR.Libreria.SAP.DIAPI;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains.CreditNotesList;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains.JournalEntriesList;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains.PurchaseInvoicesList;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;
using SICER.EXT.TOSCR.Libreria.SAP.SharedModels;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods;
//using SICER.EXT.TOSCR.Libreria.Tools;
//using SICER.EXT.TOSCR.Libreria.UriColl.OSL;
using SICER.EXT.TOSCR.Herramientas;
using SICER.EXT.TOSCR.Modelos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Configuration;
using SICER.EXT.TOSCR.Libreria.DTOs;

namespace SICER.EXT.TOSCR.Procesos
{
    class ControlDeCuentasPorPagar : Useful
    {
        //private string msg;
        //static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ControlDeCuentasPorPagar()
        {
            string methodName = "ControlDeCuentasPorPagar";
            string endPointUrl, queryUrl, fullUrl;
            List<PurchaseInvoice> pendingCanceledInvoices = null;
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    if (company.DBType == (int)SAPbobsCOM.BoDataServerTypes.dst_HANADB)
                    {
                        using (var slc = new ServiceLayerConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw))
                        {
                            ControlDeFacturaDeProveedor(slc, company);

                            if (!company.ActTpFundReturn) continue;
                            ControlDeNotaDeCrédito(slc, company);
                        }
                    }
                    else // SQL SERVER
                    {
                        // TODO: ControlDeCuentasPorPagar DI API
                        // Realizamos el query para determinar si existen documentos por procesar:
                        endPointUrl = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData")+ "oDataSb1M/";
                        //endPointUrl = SICER.EXT.TOSCR.Libreria.UriColl.ASL.aODataSAPApi.GetUriBaseAddress_oDATA().AbsoluteUri;
                        //queryUrl = "?$select=DocEntry,U_SCR_COS,U_SCR_TOS,CardCode&$filter=U_MSS_ORPT eq 'S' and U_SCR_MGD eq 'N' and DocStatus eq 'C'";
                        queryUrl = $"{company.SAPdbName}/PurchaseInvoices?$select=DocEntry,U_SCR_COS,U_SCR_TOS,CardCode&$filter=U_MSS_ORPT eq 'S' and U_SCR_MGD eq 'N' and DocStatus eq 'C'&$count=true";
                        fullUrl = string.Concat(endPointUrl, queryUrl);
                        var result = JObject.Parse(ApiHelper.Get(fullUrl));
                        if ((int)result["@odata.count"] > 0)
                        {
                            pendingCanceledInvoices = JsonConvert.DeserializeObject<List<PurchaseInvoice>>((string)result["value"]);
                        }
                        else
                        {
                            return; // TODO: Falta considerar a las Notas De Crédito
                        }

                        using (var cnn = new DIAPIConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw,
                        company.SAPuserDB, company.SAPpassDB, company.DBType, company.SAPdbServer, company.SAPLicenseServer))
                        {
                            ControlDeFacturaDeProveedor(cnn, company, pendingCanceledInvoices);

                            //if (!company.ActTpFundReturn) continue;
                            //ControlDeNotaDeCrédito(slc, company);
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                     Environment.MachineName, string.Empty);
            }
        }

        void ControlDeNotaDeCrédito(ServiceLayerConnection slc, Company company)
        {
            string methodName = "ControlDeCuentasPorPagar/ControlDeNotaDeCrédito";
            JavaScriptSerializer js;
            IRestResponse iResponse;
            CreditNotesList creditNotes;
            VendorPayments vendorPayments = null;
            TpFundTransac tpFundTransac;
            TpFund tpFund;
            Policy policy;
            string sCreditNotesfilter;
            string errorMessage = string.Empty;
            try
            {
                sCreditNotesfilter = "?$select=DocEntry,U_SCR_COS,U_SCR_TOS,CardCode,DocumentLines&$filter=U_MSS_ORPT eq 'S' and U_SCR_MGD eq 'N' and DocumentStatus eq 'bost_Close'";
                if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                {
                    sCreditNotesfilter += " and U_MSS_WRE_Migrado eq 'N' ";
                }

                iResponse = new CreditNoteDAO(slc).GetCreditNotes(sCreditNotesfilter);
                if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                {
                    throw new Exception($"[ServiceLayer.Exception] (GetCreditNotes) :: {new ExceptionHandler(iResponse.Content).ErrorMessage}");
                }

                js = new JavaScriptSerializer();
                creditNotes = js.Deserialize<CreditNotesList>(iResponse.Content);
                int iProcesados = 0;
                foreach (var cNote in creditNotes.value)
                {
                    try
                    {
                        var oVendorPayment = GetVendorPayment(company, cNote.DocEntry, 14, "C");

                        // VALIDAMOS Y OBTENEMOS EL FONDO O INFORME DE GASTOS (REEMBOLSO)
                        if (string.IsNullOrEmpty(cNote.U_SCR_COS))
                        {
                            errorMessage = " No se ha identificado el código de fondo de cliente la nota de crédito este no existe. ";

                            throw new Exception(errorMessage);
                        }
                        if (!int.TryParse(cNote.U_SCR_COS, out int idFund))
                        {
                            var tpFundList = TpFundDAO.GetTpFunds(tpFundCode: cNote.U_SCR_COS.ToString()); // Obtenemos el fondo (caja chica, entrega a rendir, vale prov)

                            if (tpFundList == null || tpFundList.Count == 0)
                            {
                                errorMessage = $"(GetFundByCode) No se ha detectado un fondo de cliente con el código especificado ({cNote.U_SCR_COS}). ";

                                throw new Exception(errorMessage);
                            }
                            else if (tpFundList.Count > 1)
                            {
                                errorMessage = $"(GetFundByCode) Se ha detectado más de un fondo con el mismo código ({cNote.U_SCR_COS}). ";

                                throw new Exception(errorMessage);
                            }

                            tpFund = tpFundList.FirstOrDefault();
                        }
                        else
                        {
                            tpFund = TpFundDAO.GetTpFundById(idFund, true);
                        }

                        //Now we get the transac
                        var tpFundTransacList = TpFundTransacDAO.GetTpFundTransactions(
                            idCompany: company.Id.ToString()
                            , idTpFund: tpFund.Id.ToString()
                            //, operationCode: pInvoice.DocEntry.ToString()
                            );

                        tpFundTransac = (from ft in tpFundTransacList
                                         where /* ft.IsIntegrated == true
                                               && */ft.IntegrationType == (int)TpFundTransIntegrationTypeEnum.Nota_de_crédito_de_clientes
                                           && ft.IntegrationCode == cNote.DocEntry.ToString()
                                         select ft).FirstOrDefault();

                        if (tpFundTransac == null)
                        {
                            errorMessage = ($"[ControlDeNotaDeCredito] No se ha identificado la transacción correspondiente al fondo de cliente con el código especificado ({cNote.U_SCR_COS}). Documento SAP N°  {cNote.DocEntry}. ");
                            throw new Exception(errorMessage);
                        }

                        policy = PolicyDAO.GetPolicyById(tpFund.IdPolicy);

                        //Registramos un nuevo pago efectuado al cliente por la devolución

                        vendorPayments = new VendorPayments();
                        vendorPayments.Series = 124; // TODO: llevar al Company
                        vendorPayments.CardCode = cNote.CardCode;
                        vendorPayments.DocType = "rCustomer";
                        vendorPayments.DocDate = DateTime.Today;
                        vendorPayments.TaxDate = DateTime.Today;
                        vendorPayments.DueDate = DateTime.Today;
                        vendorPayments.DocCurrency = tpFund.FundCurr;
                        vendorPayments.DocRate = oVendorPayment.DocRate; //tpFund.FundCurr == company.MainCurrency ? 0 : decimal.Parse(data.DocRate);
                        vendorPayments.CashAccount = policy.BridgeAccount ?? company.DefTempAccount;
                        vendorPayments.CashSum = tpFund.FundCurr == company.MainCurrency ? oVendorPayment.SumApplied : oVendorPayment.AppliedFC;
                        vendorPayments.Remarks = oVendorPayment.Comments;
                        vendorPayments.JournalRemarks = oVendorPayment.Comments;

                        vendorPayments.PaymentInvoices = new List<PaymentInvoices>()
                        {
                            new PaymentInvoices(){
                                DocEntry = GetJournalEntryTransId(slc, tpFundTransacList),
                                InvoiceType = "it_Receipt",
                                DiscountPercent = 0,
                                DocLine = 1,
                                InstallmentId = 1,
                                DocRate = oVendorPayment.DocRate,//tpFund.FundCurr == company.MainCurrency ? 0 : decimal.Parse(data.DocRate),
                                SumApplied = oVendorPayment.SumApplied,
                                AppliedFC = oVendorPayment.AppliedFC
                            }
                        };

                        //var json = JsonConvert.SerializeObject(vendorPayments
                        //       , Formatting.None
                        //       , new JsonSerializerSettings
                        //       {
                        //           NullValueHandling = NullValueHandling.Ignore
                        //       });

                        iResponse = new VendorPaymentDAO(slc).CreateVendorPayment(vendorPayments);

                        if (iResponse.StatusCode != HttpStatusCode.Created && iResponse.StatusCode != HttpStatusCode.OK)
                        {
                            errorMessage = ($"[ServiceLayer.Exception] (CreateVendorPayment) :: {new ExceptionHandler(iResponse.Content).ErrorMessage}. ");
                            throw new Exception(errorMessage);
                        }
                        else
                        {
                            js = new JavaScriptSerializer();
                            vendorPayments = js.Deserialize<VendorPayments>(iResponse.Content);

                            TpFundTransacDAO.CreateTpFundTransDet(new TpFundTransDet()
                            {
                                IdTpFundTransac = tpFundTransac.Id,
                                IntegrationDate = DateTime.Now,
                                IntegrationCode = vendorPayments.DocEntry.ToString(),
                                IntegrationType = (int)FundTransDetIntegrationTypeEnum.Pago_efectuado,
                                IdExpense = null,
                                IdExpReport = null,
                                CreatedAt = DateTime.Now,
                                IdCreaUser = 0,
                                IsDeleted = false
                            });
                        }

                        try
                        {
                            tpFundTransac.AccountCode = oVendorPayment.TrsfrAcct;
                            tpFundTransac.TransCurr = oVendorPayment.DocCurr;
                            tpFundTransac.TransDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                            tpFundTransac.TransRate = oVendorPayment.DocRate;
                            tpFundTransac.TransType = (int)TpFundTransTypeEnum.Cargo;
                            tpFundTransac.TransSubType = (int)TpFundTransSubTypeEnum.Devolución;
                            tpFundTransac.PaymentMethod = (int)TpFundTransPaymentMethodEnum.Transferencia;
                            tpFundTransac.OperationCode = oVendorPayment.TrsfrRef;
                            tpFundTransac.Debit = 0;
                            tpFundTransac.Credit = oVendorPayment.SumApplied;
                            tpFundTransac.FCDebit = 0;
                            tpFundTransac.FCCredit = oVendorPayment.AppliedFC;
                            tpFundTransac.TransAmnt = oVendorPayment.SumApplied;
                            tpFundTransac.FCTransAmnt = oVendorPayment.AppliedFC;
                            tpFundTransac.Comment = oVendorPayment.Comments.GetStringBySize(250);
                            tpFundTransac.PaymentDocEntry = oVendorPayment.DocEntry.ToString();
                            tpFundTransac.UpdateAt = DateTime.Now;
                            tpFundTransac.IdUpdUser = 0;

                            TpFundTransacDAO.CreateTpFundTransDet(new TpFundTransDet()
                            {
                                IdTpFundTransac = tpFundTransac.Id,
                                IntegrationDate = DateTime.Now,
                                IntegrationCode = oVendorPayment.DocEntry.ToString(),
                                IntegrationType = (int)FundTransDetIntegrationTypeEnum.Pago_efectuado,
                                IdExpense = null,
                                IdExpReport = null,
                                CreatedAt = DateTime.Now,
                                IdCreaUser = 0,
                                IsDeleted = false
                            });

                            TpFundTransacDAO.UpdateTpFundTransac(tpFundTransac);
                        }
                        catch (WebException we)
                        {
                            HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                            StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                            js = new JavaScriptSerializer();
                            SrvException error = js.Deserialize<SrvException>(reader.ReadToEnd());

                            if (error != null)
                            {
                                errorMessage = ("[" + error.Capa + ".Exception] (UpdateTpFundTransac / CreateTpFundTransDet) " + error.Descripcion + ".");
                            }
                            else
                            {
                                errorMessage = (" (UpdateTpFundTransac / CreateTpFundTransDet) Error desconocido mientras se actualizaba el TpFundTransac .");
                            }

                            throw new Exception(errorMessage);
                        }

                        //Recuperamos la nota de crédito para obtener e tipo de cambio o la fecha.
                        decimal transRate = 0;
                        var cn = GetCreditNote(slc, cNote.DocEntry);
                        if (tpFund.FundCurr != tpFundTransac.TransCurr
                            && cn.DocRate == 0)
                        {
                            transRate = GetCurrencyRate(slc
                                , cn.DocCurrency == company.MainCurrency ? tpFund.FundCurr : cn.DocCurrency
                                , cn.DocDate);
                        }
                        else
                        {
                            transRate = cn.DocRate;
                        }

                        CommitTpBalanceProcessCore(company, tpFund, false, true
                           , (company.MainCurrency == tpFundTransac.TransCurr ? tpFundTransac.TransAmnt : tpFundTransac.FCTransAmnt)
                           , cn.DocCurrency
                           , transRate);

                        //UpdateCreditNote(company, slc, cNote.DocEntry);
                        UpdateCreditNote(slc, company, cNote.DocEntry, "Y");

                        iProcesados++;
                    }

                    catch (Exception ex)
                    {
                        errorMessage = ("[CreditNote N°: " + cNote.DocEntry + "] " + ex.Message);
                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);

                        CancelVendorPayment(slc, vendorPayments);

                        try
                        {
                            UpdateCreditNote(slc, company, cNote.DocEntry, "Y", ex.Message);
                        }
                        catch (Exception e)
                        {
                            Logger.LoggerInstance().LogError(e, methodName, string.Empty, Environment.MachineName, string.Empty);
                        }

                        continue;
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                     Environment.MachineName, string.Empty);
            }
        }

        private GetPaymentByDocumentIdData GetVendorPayment(Company company, int DocEntry, int invType, string docType)
        {
            var result = new List<GetPaymentByDocumentIdData>();

            if (company.DBType == (int)BoDataServerTypes.dst_HANADB)
            {
                result = new VendorPaymentXS().GetPaymentByDocumentId(company.SAPdbName, DocEntry, invType, docType);
            }
            else
            {
                //string url = COMMON.UriColl.ASL.aODataSAPApi.GetUriBaseAddress_API().AbsoluteUri;
                string url = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData") + "ApiSb1/";
                url += $"VendorPayments/GetByDocumentId/?documentId={DocEntry}&invType={invType}&docType={docType}&Cancelled='N'";
                result = (List<GetPaymentByDocumentIdData>)ApiHelper.Get(url, typeof(List<List<GetPaymentByDocumentIdData>>));
            }

            return result.FirstOrDefault();
        }

        private int GetJournalEntryTransId(ServiceLayerConnection cnn, List<TpFundTransac> tpFundTransacList)
        {
            string msg;
            var tpFundTransac = (from ft in tpFundTransacList
                                 where ft.IsIntegrated == true
                                   && ft.TransType == (int)TpFundTransTypeEnum.Abono
                                   && ft.TransSubType == (int)TpFundTransSubTypeEnum.Apertura
                                 orderby ft.Id ascending
                                 select ft).FirstOrDefault();

            if (tpFundTransac == null)
            {
                msg = ("[ControlDeNotaDeCredito] No se ha identificado la transacción correspondiente al abono / apertura de fondo de cliente con el código especificado.");
                throw new Exception(msg);
            }
            var sJournalEntryFilter = string.Format("?$filter=Original eq {0} and OriginalJournal eq 'ttReceipt'", tpFundTransac.PaymentDocEntry);

            var iResponse = new JournalEntryDAO(cnn).GetJournalEntries(sJournalEntryFilter);
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                msg = ($"[ServiceLayer.Exception] (GetCreditNotes) :: {new ExceptionHandler(iResponse.Content).ErrorMessage}");

                throw new Exception(msg);
            }

            var js = new JavaScriptSerializer();
            var je = js.Deserialize<JournalEntriesList>(iResponse.Content);

            return je.value.FirstOrDefault().JdtNum.Value;
        }

        void ControlDeFacturaDeProveedor(ServiceLayerConnection slc, Company company)
        {
            JavaScriptSerializer js;
            IRestResponse iResponse;
            string sfilter;
            PurchaseInvoicesList purchaseInvoices;
            VendorPayments vendorPayments = null;
            JournalEntries journalEntry = null;
            JournalEntryLines journalEntryLines;
            Fund fund;
            ExpReport expReport;
            Policy policy;
            FundTransac fundTransac;
            FundTransacDet fundTransacDet;
            MailModel mailModel = null;
            User requestUser;
            User approvUser;
            BPartner bPartner;
            TpFund tpFund;
            FundRequest fundRequest;

            string errorMessage;
            string methodName = "ControlDeCuentasPorPagar/ControlDeFacturaDeProveedor";

            try
            {
                sfilter = "?$select=DocEntry,U_SCR_COS,U_SCR_TOS,CardCode,DocumentLines&$filter=U_MSS_ORPT eq 'S' and U_SCR_MGD eq 'N' and DocumentStatus eq 'bost_Close'";
                if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                {
                    sfilter += " and U_MSS_WRE_Migrado eq 'N' ";
                }

                iResponse = new PurchaseInvoiceDAO(slc).GetPurchaseInvoices(sfilter);
                if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                {
                    throw new Exception($"[ServiceLayer.Exception] (GetPurchaseInvoices) {new ExceptionHandler(iResponse.Content).ErrorMessage}");
                }

                js = new JavaScriptSerializer();
                purchaseInvoices = js.Deserialize<PurchaseInvoicesList>(iResponse.Content);
                int iProcesados = 0;
                foreach (var pInvoice in purchaseInvoices.value)
                {
                    try
                    {
                        var oVendorPayment = GetVendorPayment(company, pInvoice.DocEntry.Value, 18, "S");

                        // VALIDAMOS Y OBTENEMOS EL FONDO O INFORME DE GASTOS
                        if (string.IsNullOrEmpty(pInvoice.U_SCR_COS))
                        {
                            errorMessage = "No se ha identificado el código de fondo / reembolso de gasto en el campo de usuario de la factura de proveedor.";
                            throw new Exception(errorMessage);
                        }

                        if (pInvoice.U_SCR_TOS == "1" || pInvoice.U_SCR_TOS == "2" || pInvoice.U_SCR_TOS == "3" || pInvoice.U_SCR_TOS == "11" || pInvoice.U_SCR_TOS == "15")
                        // 1:Apertura de entrega a rendir, 2:Apertura de caja chica, 3:Apertura de vale provisional, 11:Liquidación de fondo, 15: Abono manual
                        {
                            if (!int.TryParse(pInvoice.U_SCR_COS, out int idFund))
                            {
                                var fundList = FundDAO.GetFundByCode(company.Id.ToString(), pInvoice.U_SCR_COS); // Obtenemos el fondo (caja chica, entrega a rendir, vale prov)

                                if (fundList == null || fundList.Count == 0)
                                {
                                    errorMessage = $"No se ha detectado un fondo con el código especificado o este ha sido anulado ({ pInvoice.U_SCR_COS }).";

                                    throw new Exception(errorMessage);
                                }
                                else if (fundList.Count > 1)
                                {
                                    errorMessage = $"Se ha detectado más de un fondo con el mismo código ({ pInvoice.U_SCR_COS }).";
                                    throw new Exception(errorMessage);
                                }

                                fund = fundList.FirstOrDefault();
                            }
                            else
                            {
                                fund = FundDAO.GetFundById(idFund, true);
                            }

                            //Now we get the transac
                            var fundTransacList = FundTransacDAO.GetFundTransactions(
                                idCompany: company.Id.ToString()
                                , idFund: fund.Id.ToString()
                                );

                            fundTransac = (from ft in fundTransacList
                                           where
                                           ////ft.IsIntegrated == true
                                           //ft.IsIntegrated == false
                                           //&& 
                                           ft.IntegrationType == (int)FundTransIntegrationTypeEnum.Factura_de_proveedor
                                           && ft.IntegrationCode == pInvoice.DocEntry.ToString()
                                           select ft).FirstOrDefault();

                            if (fundTransac == null && oVendorPayment == null)
                            {
                                errorMessage = $"La factura corresponde a una anulación de otra que ha tenido origen en SICER. Esta factura no será procesada. Código de fondo: { pInvoice.U_SCR_COS }.";
                                throw new Exception(errorMessage);
                            }
                            if (fundTransac == null)
                            {
                                errorMessage = $"La factura no ha sido procesada por no tener origen en SICER, por lo tanto no será procesada. Código de fondo: { pInvoice.U_SCR_COS }.";
                                throw new Exception(errorMessage);
                            }

                            if (oVendorPayment == null) //Anulación/ cancelación sin pago
                            {
                                ProcesarFacturaAnulada(slc, company, fund, fundTransac);

                                iProcesados++;
                                return;
                            }

                            policy = PolicyDAO.GetPolicyById(fund.IdPolicy, true);
                            fundRequest = fund.IdFundRequest.HasValue ? FundReqDAO.GetFundRequestById(fund.IdFundRequest.Value) : null;
                            approvUser = fundRequest != null && fundRequest.IdApprover.HasValue ? UserDAO.GetUserById(fundRequest.IdApprover.Value) : null;
                            bPartner = fundRequest != null && fundRequest.IdBPartner.HasValue ? BPartnerDAO.GetBPartnerById(fundRequest.IdBPartner.Value) : null;
                            tpFund = fundRequest != null && fundRequest.IdTpFund.HasValue ? TpFundDAO.GetTpFundById(fundRequest.IdTpFund.Value) : null;
                            requestUser = UserDAO.GetUserById(fund.IdOwnUser);

                            var JElist = new List<JournalEntryLines>();
                            journalEntryLines = new JournalEntryLines();
                            journalEntryLines.Line_ID = 0;
                            journalEntryLines.AccountCode = policy.BridgeAccount ?? company.DefTempAccount;  //line.AccountCode;
                            journalEntryLines.ShortName = policy.BridgeAccount ?? company.DefTempAccount; // line.AccountCode;
                            journalEntryLines.TaxDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                            journalEntryLines.DueDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                            journalEntryLines.VatDate = oVendorPayment.TrsfrDate;
                            journalEntryLines.Reference1 = fund.FundCode;
                            journalEntryLines.Reference2 = requestUser.FirstName + " " + requestUser.LastName;
                            journalEntryLines.AdditionalReference = requestUser.EmployCod;
                            journalEntryLines.FCCurrency = company.MainCurrency == fund.FundCurr ? null : fund.FundCurr;
                            journalEntryLines.Debit = 0;
                            journalEntryLines.Credit = oVendorPayment.SumApplied;
                            journalEntryLines.FCDebit = 0;
                            journalEntryLines.FCCredit = oVendorPayment.AppliedFC;

                            if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                            {
                                journalEntryLines.U_MSS_ABOR = approvUser != null ? approvUser.AliasName : null;
                                journalEntryLines.U_MSS_CDSN = bPartner != null ? bPartner.CardCode : null;
                                journalEntryLines.U_MSS_NMSN = bPartner != null ? bPartner.CardName : null;
                                journalEntryLines.U_MSS_TPGT = fundRequest == null ? null : fundRequest.FundType == (int)FundRequestTypeEnum.Vale_provisional ? "GC" : "GE";
                                journalEntryLines.U_MSS_NROS = fundRequest != null ? fundRequest.OrderCode + "-" + fundRequest.OrderName : null;
                                journalEntryLines.U_MSS_NROPF = tpFund != null ? tpFund.TpFundCode : null;
                                journalEntryLines.U_MSS_PRFD = fundRequest == null ? null : fundRequest.IdTpFund.HasValue ? "Y" : fund.FundType == (int)FundTypeEnum.Vale_provisional ? "N" : null;
                            }

                            JElist.Add(journalEntryLines);

                            journalEntryLines = new JournalEntryLines();
                            journalEntryLines.Line_ID = 1;
                            journalEntryLines.AccountCode = fund.AccountCode.Trim();
                            journalEntryLines.ShortName = (fund.FundType == (int)FundTypeEnum.Caja_chica) ? null : pInvoice.CardCode;
                            journalEntryLines.TaxDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                            journalEntryLines.DueDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                            journalEntryLines.VatDate = oVendorPayment.TrsfrDate;
                            journalEntryLines.Reference1 = fund.FundCode;
                            journalEntryLines.Reference2 = requestUser.FirstName + " " + requestUser.LastName;
                            journalEntryLines.AdditionalReference = requestUser.EmployCod;
                            journalEntryLines.FCCurrency = company.MainCurrency == fund.FundCurr ? null : fund.FundCurr;
                            journalEntryLines.Debit = oVendorPayment.SumApplied;
                            journalEntryLines.Credit = 0;
                            journalEntryLines.FCDebit = oVendorPayment.AppliedFC;
                            journalEntryLines.FCCredit = 0;

                            if (policy.CashFlowItem.HasValue && (fund.FundType == (int)FundTypeEnum.Caja_chica))
                            {
                                journalEntryLines.CashFlowAssignments = new Cashflowassignment[]
                                {
                                    new Cashflowassignment()
                                    {
                                        //CashFlowAssignmentsID = 888,
                                        CashFlowLineItemID = policy.CashFlowItem.Value,
                                        AmountLC = oVendorPayment.SumApplied,
                                        AmountFC = oVendorPayment.AppliedFC,
                                        JDTLineId = 1
                                    }
                                };
                            }

                            if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                            {
                                ////Campos de usuario REM
                                journalEntryLines.U_MSS_ABOR = approvUser != null ? approvUser.AliasName : null;
                                journalEntryLines.U_MSS_CDSN = bPartner != null ? bPartner.CardCode : null;
                                journalEntryLines.U_MSS_NMSN = bPartner != null ? bPartner.CardName : null;
                                journalEntryLines.U_MSS_TPGT = fundRequest == null ? null : fundRequest.FundType == (int)FundRequestTypeEnum.Vale_provisional ? "GC" : "GE";
                                journalEntryLines.U_MSS_NROS = fundRequest != null ? fundRequest.OrderCode + "-" + fundRequest.OrderName : null;
                                journalEntryLines.U_MSS_NROPF = tpFund != null ? tpFund.TpFundCode : null;
                                journalEntryLines.U_MSS_PRFD = fundRequest == null ? null : fundRequest.IdTpFund.HasValue ? "Y" : fund.FundType == (int)FundTypeEnum.Vale_provisional ? "N" : null;
                            }

                            JElist.Add(journalEntryLines);

                            journalEntry = new JournalEntries();
                            journalEntry.ReferenceDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                            journalEntry.DueDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                            journalEntry.TaxDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                            journalEntry.Memo = fund.Comments.GetStringBySize(50);
                            journalEntry.TransactionCode = fund.FundType == (int)FundTypeEnum.Entrega_a_rendir ? company.TransacCode2 /*"0111"*/
                                : fund.FundType == (int)FundTypeEnum.Vale_provisional ? company.TransacCode3/*"0110"*/ : null;

                            journalEntry.Reference = fund.FundCode;
                            journalEntry.Reference2 = string.Join(" ", requestUser.FirstName, requestUser.LastName).GetStringBySize(100);
                            journalEntry.Reference3 = requestUser.EmployCod.GetStringBySize(27);
                            journalEntry.JournalEntryLines = JElist;

                            // Creamos el asiento que reclasifica el importe de la cuenta puente a la definitiva.
                           
                            bool success = new JournalEntryDAO(slc).CreateJournalEntry(ref journalEntry, out errorMessage);
                            if (success)
                            {
                                try
                                {
                                    //js = new JavaScriptSerializer();
                                    //journalEntry = js.Deserialize<JournalEntries>(iResponse.Content);

                                    fundTransacDet = new FundTransacDet()
                                    {
                                        IdFundTransac = fundTransac.Id,
                                        IntegrationDate = DateTime.Now,
                                        IntegrationCode = journalEntry.JdtNum.ToString(),
                                        IntegrationType = (int)FundTransDetIntegrationTypeEnum.Registro_en_el_diario,
                                        IdExpense = null,
                                        IdExpReport = null,
                                        CreatedAt = DateTime.Now,
                                        IdCreaUser = 0,
                                        IsDeleted = false
                                    };

                                    FundTransacDAO.CreateFundTransacDet(fundTransacDet);

                                    fundTransac.AccountCode = oVendorPayment.TrsfrAcct;
                                    fundTransac.TransCurr = oVendorPayment.DocCurr;
                                    fundTransac.TransDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                                    fundTransac.TransAccDate = oVendorPayment.TrsfrDate ?? DateTime.Today;
                                    fundTransac.TransRate = oVendorPayment.DocRate;

                                    fundTransac.PaymentMethod = (int)FundTransPaymentMethodEnum.Transferencia;
                                    fundTransac.OperationCode = oVendorPayment.TrsfrRef;
                                    fundTransac.Debit = oVendorPayment.SumApplied;
                                    fundTransac.Credit = 0;
                                    fundTransac.FCDebit = oVendorPayment.AppliedFC;
                                    fundTransac.FCCredit = 0;
                                    fundTransac.TransAmnt = oVendorPayment.SumApplied;
                                    fundTransac.SCTransAmnt = oVendorPayment.SumApplied;
                                    fundTransac.FCTransAmnt = oVendorPayment.AppliedFC;
                                    fundTransac.Comment = oVendorPayment.Comments.GetStringBySize(250);
                                    fundTransac.IsIntegrated = true;
                                    //fundTransac.IntegrationDate = DateTime.Now;
                                    //fundTransac.IntegrationCode = pInvoice.DocEntry.ToString();
                                    fundTransac.PaymentDocEntry = oVendorPayment.DocEntry.ToString();
                                    //fundTransac.IsDeleted = false;
                                    fundTransac.UpdateAt = DateTime.Now;
                                    fundTransac.IdUpdUser = 0;

                                    fundTransacDet = new FundTransacDet()
                                    {
                                        IdFundTransac = fundTransac.Id,
                                        IntegrationDate = DateTime.Now,
                                        IntegrationCode = oVendorPayment.DocEntry.ToString(),
                                        IntegrationType = (int)FundTransDetIntegrationTypeEnum.Pago_efectuado,
                                        IdExpense = null,
                                        IdExpReport = null,
                                        CreatedAt = DateTime.Now,
                                        IdCreaUser = 0,
                                        IsDeleted = false
                                    };

                                    
                                    FundTransacDAO.CreateFundTransacDet(fundTransacDet);
                                    FundTransacDAO.UpdateFundTransac(fundTransac);

                                    if (pInvoice.U_SCR_TOS == "1" || pInvoice.U_SCR_TOS == "2" || pInvoice.U_SCR_TOS == "3")
                                    {
                                        fund.Status = (int)FundStatusEnum.Aperturado;
                                        fund.IdUpdUser = 0;
                                        FundDAO.UpdateFund(fund);
                                        //fund = FundDAO.UpdateFund(fund);
                                    }
                                }
                                catch (WebException we)
                                {
                                    HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                                    StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                                    js = new JavaScriptSerializer();
                                    SrvException error = js.Deserialize<SrvException>(reader.ReadToEnd());

                                    if (error != null)
                                    {
                                        errorMessage = $"[{error.Capa}.Exception] (UpdateFundTransac / CreateFundTransacDet) {error.Descripcion}.";
                                    }
                                    else
                                    {
                                        errorMessage = " (UpdateFundTransac / CreateFundTransacDet) Error desconocido mientras se actualizaba el fundTransac.";
                                    }

                                    throw new Exception(errorMessage);
                                }
                            }
                            else
                            {
                                throw new Exception(errorMessage);
                            }

                            //Construcción de modelos de correos a enviarse según contexto.
                            try
                            {
                                if (pInvoice.U_SCR_TOS == "1" || pInvoice.U_SCR_TOS == "2" || pInvoice.U_SCR_TOS == "3") // MENSAJE POR APERTURA DE FONDO
                                {
                                    mailModel = new MailModel()
                                    {
                                        To = requestUser.Email,
                                        ToName = requestUser.FirstName.ToTitleCase(),
                                        From = null,
                                        IdCompany = company.Id,
                                        BodyMessage = new string[] {
                                            fundRequest != null ? $"El importe de su solicitud con código {fundRequest.Code} ha sido procesado.": "",
                                            "",
                                            $"Se le ha asignado un nuevo fondo de tipo {fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower)}.",
                                            "",
                                            "▪ Código           : " + fund.FundCode ?? "(No especificado)",
                                            "▪ Nombre           : " + fund.FundName ?? "(No especificado)",
                                            "▪ Monto disponible : " + string.Format("{0} {1}", fund.FundCurr, (fund.FundCurr == company.MainCurrency ? oVendorPayment.SumApplied : oVendorPayment.AppliedFC).ToString("N" + company.NumberDecimal)),
                                            "▪ Vencimiento      : " + (fund.DueDate.HasValue ? fund.DueDate.Value.ToString("dd/MM/yyyy") : "Nunca"),
                                            "▪ Estado           : " + Enum.GetName(typeof(FundStatusEnum), fund.Status).Replace("_", " "),
                                            "",
                                            "Accede al portal mediante el siguiente enlace para mayor información. "
                                        },
                                        Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                                        Subject = "Confirmación de apertura de fondo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower),
                                        TypeMessage = (int)TypeMessageEnum.tme_confirm,
                                        CodStatus = null,
                                        LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                                        LinkReject = "",
                                        TextStatus = null
                                    };
                                }
                                else // MENSAJE POR CUALQUIER OTRO TIPO DE ABONO REALIZADO
                                {
                                    //fund = FundDAO.GetFundById(fundTransac.IdFund, true);
                                    mailModel = new MailModel()
                                    {
                                        To = requestUser.Email,
                                        ToName = requestUser.FirstName.ToTitleCase(),
                                        From = null,
                                        IdCompany = company.Id,
                                        BodyMessage = new string[] {
                                            $"Un nuevo abono en su fondo con código {fund.FundCode} ha sido efectuado. ",
                                            "",
                                            "▪ Nombre del fondo     : " + fund.FundName ?? "(No especificado)",
                                            "▪ Importe abonado      : " + $"{fund.FundCurr} {(fund.FundCurr == company.MainCurrency ? oVendorPayment.SumApplied : oVendorPayment.AppliedFC).ToString("N" + company.NumberDecimal)}",
                                            "▪ Fecha de operación   : " + (oVendorPayment.TrsfrDate ?? DateTime.Today).ToString("dd/MM/yyyy"),
                                            "▪ Referencia           : " + oVendorPayment.TrsfrRef ?? "(No especificado)",
                                            "",
                                            "Accede al portal mediante el siguiente enlace para mayor información. "
                                        },
                                        Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                                        Subject = "Confirmación de nuevo abono al fondo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower),
                                        TypeMessage = (int)TypeMessageEnum.tme_confirm,
                                        CodStatus = null,
                                        LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                                        LinkReject = "",
                                        TextStatus = null
                                    };
                                }
                            }
                            catch (Exception) { }
                        }
                        else if (pInvoice.U_SCR_TOS == "14")
                        { // 14:Abono por rendición

                            if (!int.TryParse(pInvoice.U_SCR_COS, out int idFund))
                            {
                                var fundList = FundDAO.GetFundByCode(company.Id.ToString(), pInvoice.U_SCR_COS); // Obtenemos el fondo (caja chica, entrega a rendir, vale prov)

                                if (fundList == null || fundList.Count == 0)
                                {
                                    errorMessage = $"No se ha detectado un fondo con el código especificado ({pInvoice.U_SCR_COS}).";
                                    throw new Exception(errorMessage);
                                }
                                else if (fundList.Count > 1)
                                {
                                    errorMessage = $"Se ha detectado más de un fondo con el mismo código ({pInvoice.U_SCR_COS}).";

                                    throw new Exception(errorMessage);
                                }

                                fund = fundList.FirstOrDefault();
                            }
                            else
                            {
                                fund = FundDAO.GetFundById(idFund, true);
                            }

                            requestUser = UserDAO.GetUserById(fund.IdOwnUser);

                            //Now we get the transac
                            //var fundTransacList = COMMON.Dao.FundTransacDAO.GetFundTransactions(
                            var fundTransacList = FundTransacDAO.GetFundTransactions(
                                idCompany: company.Id.ToString()
                                , idFund: fund.Id.ToString()
                                );

                            fundTransac = (from ft in fundTransacList
                                           where
                                           //ft.IsIntegrated == true
                                           //&& 
                                           ft.IntegrationType == (int)FundTransIntegrationTypeEnum.Factura_de_proveedor
                                           && ft.IntegrationCode == pInvoice.DocEntry.ToString()
                                           select ft).FirstOrDefault();

                            if (fundTransac == null)
                            {
                                errorMessage = $"No se ha identificado la transacción correspondiente al fondo con el código especificado ({pInvoice.U_SCR_COS}).";
                                throw new Exception(errorMessage);
                            }

                            // Si es "ABONO POR RENDICIÓN", deberá utilizarse la cuenta asociada por el pago a cuenta. Esto se deberá obtener desde el pago efectuado                            
                            // Recuperamos los gastos relacionados al informe de gastos: 
                            var expenses = ExpenseDAO.GetExpensesByIdExpReport(fundTransac.IdExpReport.Value).OrderByDescending(x => x.Id).ToList();
                            // Recuperamos solo el último de la lista porque se procesaron en SAP de forma ascendente. El último (en teoría) tiene el pago a cuenta
                            var fundtransacDets = new List<FundTransacDet>();
                            foreach (var item in expenses)
                            {
                                var funTransacDets = FundTransacDAO.GetFundTransacDetails(idExpense: item.Id.ToString()
                                , idExpReport: item.IdExpReport.Value.ToString()
                                , integrationType: "2" // Pago recibido
                                );

                                var ftd = funTransacDets.FirstOrDefault();
                                if (ftd != null && ftd.IsPayNoDoc)
                                {
                                    fundtransacDets.Add(ftd);
                                }
                            }

                            vendorPayments = new VendorPayments();
                            vendorPayments.Series = null;
                            vendorPayments.CardCode = requestUser.EmployCod;
                            vendorPayments.DocType = "rSupplier";
                            vendorPayments.DocDate = DateTime.Today;
                            vendorPayments.TaxDate = DateTime.Today;
                            vendorPayments.DueDate = DateTime.Today;
                            vendorPayments.DocCurrency = oVendorPayment.DocCurr;
                            vendorPayments.DocRate = oVendorPayment.DocRate;
                            vendorPayments.CashAccount = company.DefTempAccount;
                            vendorPayments.CashSum = oVendorPayment.SumApplied;
                            vendorPayments.Remarks = "";
                            vendorPayments.JournalRemarks = "";
                            vendorPayments.PaymentInvoices = new List<PaymentInvoices>();

                            foreach (var funcTransacDet in fundtransacDets)
                            {
                                var docEntry = int.Parse(funcTransacDet.IntegrationCode ?? "0");
                                GetDataForPaymentInvoice(slc, company, docEntry, out int jdtNum, out int docLine, out decimal? docRate, out decimal sumApplied, out decimal appliedFC);

                                vendorPayments.PaymentInvoices.Add(new PaymentInvoices()
                                {
                                    DocEntry = jdtNum,
                                    InvoiceType = "it_Receipt",
                                    DiscountPercent = 0,
                                    DocLine = docLine,//2,
                                    InstallmentId = 1,//installmentId,//1,
                                    DocRate = docRate,//oVendorPayment.DocRate,
                                    SumApplied = sumApplied,//oVendorPayment.SumApplied,
                                    AppliedFC = appliedFC,//oVendorPayment.AppliedFC
                                });

                            }

                            bool success = new VendorPaymentDAO(slc).CreateVendorPayment(ref vendorPayments, out errorMessage);
                            if (success == false)
                            {
                                throw new Exception(errorMessage);
                            }

                            if (!fundTransac.IsIntegrated)
                            {
                                fundTransac.IdUpdUser = ((fundTransac.IdUpdUser ?? -1) == -1 ? 0 : fundTransac.IdUpdUser);
                                fundTransac.IsIntegrated = true;
                                FundTransacDAO.UpdateFundTransac(fundTransac);
                                //COMMON.Dao.FundTransacDAO.UpdateFundTransac(fundTransac);
                            }

                            expReport = ExpReportDAO.GetExpReportById(fundTransac.IdExpReport.Value);

                            mailModel = new MailModel()
                            {
                                To = requestUser.Email,
                                ToName = requestUser.FirstName.ToTitleCase(),
                                From = null,
                                IdCompany = company.Id,
                                BodyMessage = new string[] {
                                            $"El abono por el excedente especificado en el informe de gastos relacionado a su fondo {fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower)} ha sido procesado.",
                                            "",
                                            "▪ Código de informe    : " + expReport.ReportNbr ?? "(No especificado)",
                                            "▪ Código de fondo      : " + fund.FundCode ?? "(No especificado)",
                                            "▪ Importe abonado      : " + $"{fund.FundCurr} {(fund.FundCurr == company.MainCurrency ? oVendorPayment.SumApplied : oVendorPayment.AppliedFC).ToString("N" + company.NumberDecimal)}",
                                            "▪ Fecha de operación   : " + (oVendorPayment.TrsfrDate ?? DateTime.Today).ToString("dd/MM/yyyy"),
                                            "▪ Referencia           : " + oVendorPayment.TrsfrRef ?? "(No especificado)",
                                            "",
                                            "Accede al portal mediante el siguiente enlace para mayor información. "
                                        },
                                Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                                Subject = "Confirmación de abono por rendición de fondo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower),
                                TypeMessage = (int)TypeMessageEnum.tme_confirm,
                                CodStatus = null,
                                LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                                LinkReject = "",
                                TextStatus = null
                            };
                        }
                        else if (pInvoice.U_SCR_TOS == "7") // 7: Reembolso de gasto
                        {
                            if (!int.TryParse(pInvoice.U_SCR_COS, out int idExpReport))
                            {
                                var reportList = ExpReportDAO.GetExpReports(idCompany: company.Id, reportNbr: pInvoice.U_SCR_COS); // Obtenemos el fondo (caja chica, entrega a rendir, vale prov)

                                if (reportList == null || reportList.Count == 0)
                                {
                                    errorMessage = $"No se ha detectado un informe de gastos con el código especificado ({pInvoice.U_SCR_COS}).";

                                    throw new Exception(errorMessage);
                                }
                                else if (reportList.Count > 1)
                                {
                                    errorMessage = $"(GetExpReports) Se ha detectado más de un informe de gasto con el mismo código ({pInvoice.U_SCR_COS}). ";

                                    throw new Exception(errorMessage);
                                }

                                expReport = reportList.FirstOrDefault();
                            }
                            else
                            {
                                expReport = ExpReportDAO.GetExpReportById(idExpReport, true);
                            }

                            requestUser = UserDAO.GetUserById(expReport.IdRequestUser);

                            try
                            {
                                mailModel = new MailModel()
                                {
                                    To = requestUser.Email,
                                    ToName = requestUser.FirstName.ToTitleCase(),
                                    From = null,
                                    IdCompany = company.Id,
                                    BodyMessage = new string[] {
                                        $"El reembolso de gastos con código \"{expReport.ReportNbr}\" ha sido procesado.",
                                        "",
                                        "▪ Título del informe   : " + expReport.Title ?? "(No especificado)",
                                        "▪ Importe total        : " + $"{expReport.Currency} {expReport.ReportTotal.ToString("N" + company.NumberDecimal)}",
                                        "▪ Importe abonado      : " + $"{expReport.Currency} {(expReport.Currency == company.MainCurrency ? oVendorPayment.SumApplied : oVendorPayment.AppliedFC).ToString("N" + company.NumberDecimal)}",
                                        "▪ Fecha de operación   : " + (oVendorPayment.TrsfrDate ?? DateTime.Today).ToString("dd/MM/yyyy"),
                                        "▪ Referencia           : " + oVendorPayment.TrsfrRef ?? "(No especificado)",
                                        "",
                                        "Accede al portal mediante el siguiente enlace para mayor información. "
                                    },
                                    Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                                    Subject = "Confirmación de abono por reembolso de gastos",
                                    TypeMessage = (int)TypeMessageEnum.tme_confirm,
                                    CodStatus = null,
                                    LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                                    LinkReject = "",
                                    TextStatus = null
                                };

                            }
                            catch (Exception) { }
                        }
                        else
                        {
                            errorMessage = ("Tipo de operación no implementado (pInvoice.U_SCR_TOS).");
                            throw new Exception(errorMessage);
                        }

                        // Actualizamos la factura de proveedor:
                        UpdatePurchaseInvoice(slc, company, pInvoice.DocEntry.Value, "Y");
                        if (mailModel != null) NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);

                        iProcesados++;
                    }
                    catch (Exception ex)
                    {
                        errorMessage = $"[PurchaseInvoice N° {pInvoice.DocEntry}] {ex.Message}";

                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);

                        CancelJournalEntry(slc, journalEntry);
                        CancelVendorPayment(slc, vendorPayments);

                        try
                        {
                            UpdatePurchaseInvoice(slc, company, pInvoice.DocEntry.Value, "Y", ex.Message);
                        }
                        catch (Exception e)
                        {
                            Logger.LoggerInstance().LogError(e, methodName, string.Empty, Environment.MachineName, string.Empty);
                        }
                        continue;
                    }
                }

            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }

        private void GetDataForPaymentInvoice(ServiceLayerConnection slc, Company company, int docEntry, out int jdtNum, out int docLine, out decimal? docRate, out decimal sumApplied, out decimal appliedFC)
        {
            string queryFilter = $"?$filter=DocEntry eq {docEntry}";
            bool bIsFC;
            docLine = 0;
            docRate = null;
            try
            {
                var entry = new JournalEntryDAO(slc).GetJournalEntryIncomingPayment(docEntry, "JdtNum,JournalEntryLines");

                jdtNum = entry.JdtNum.Value;

                var incomingPayment = IncomingPaymentDAO.Search(slc, queryFilter, out string errorMessage).FirstOrDefault();
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    throw new Exception(errorMessage);
                }

                bIsFC = (incomingPayment.DocCurrency != company.MainCurrency);
                if (bIsFC)
                {
                    docRate = incomingPayment.DocRate;
                }

                decimal amountPaid = (incomingPayment.TransferSum ?? 0) + (incomingPayment.CashSum ?? 0) + (incomingPayment.BankChargeAmount ?? 0);
                decimal amountPaidFC = bIsFC ? Math.Round((incomingPayment.TransferSum ?? 0) / (incomingPayment.DocRate ?? 1), company.NumberDecimal) + (incomingPayment.CashSumFC ?? 0) + (incomingPayment.BankChargeAmountInFC ?? 0) : 0;

                decimal total = incomingPayment.PaymentInvoices.Sum(i => (i.SumApplied ?? 0));
                decimal totalFC = bIsFC ? incomingPayment.PaymentInvoices.Sum(i => (i.AppliedFC ?? 0)) : 0;

                sumApplied = amountPaid - total;
                appliedFC = amountPaidFC - totalFC;

                foreach (var item in entry.JournalEntryLines)
                {
                    if ((item.ShortName == incomingPayment.CardCode))
                    {
                        docLine = item.Line_ID.Value;
                        break;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ProcesarFacturaAnulada(ServiceLayerConnection slc, Company company, Fund fund, FundTransac fundTransac)
        {
            /// Cambiamos el estado de la solicitud a pendiente y eliminamos el último registro de aprobación: 
            FundRequest fundRequest;
            List<FundReqTrace> fundReqTraces;
            List<Workflow> workflows;
            Workflow workflow;
            MailModel mailModel = null;
            User userAppr = null;
            User userOwner = null;
            string emailTo = string.Empty
                , toName = string.Empty
                , comments = string.Empty;

            try
            {
                if (fund.IdFundRequest.HasValue)
                {
                    // Cambiamos el estado de la solicitud, anulamos el fondo y armanos el modelo de correo
                    fundRequest = FundReqDAO.GetFundRequestById(fund.IdFundRequest.Value, true);
                    fundRequest.Status = (int)FundRequestStatusEnum.Abierto;
                    fundRequest.SubStatus = (int)FundRequestSubStatusEnum.En_proceso;
                    fundRequest.IdUpdUser = 0; //SYSTEM
                    FundReqDAO.UpdateFundRequest(fundRequest);

                    //Recuperamos el workflow para determinar el ultimo nivel de aprobación
                    workflows = WorkflowDAO.GetWorkflowByIdPolicy(fundRequest.IdPolicy);
                    workflow = (from w in workflows
                                orderby w.Level descending
                                select w).FirstOrDefault();

                    var traces = FundReqTraceDAO.GetFundReqTraceByIdFundReq(fundRequest.Id);

                    //Recuperamos solo la trazabilidad del último nivel del workflow.
                    fundReqTraces = (from frt in traces
                                     where frt.Level == workflow.Level
                                     select frt).ToList();

                    //Eliminamos la trazabilidad
                    foreach (var item in fundReqTraces)
                    {
                        FundReqTraceDAO.DeleteFundReqTrace(item);
                    }

                    //Eliminamos el fondo generado.
                    fund.IdUpdUser = 0; // SYSTEM
                    FundDAO.DeleteFund(fund, ApiHelper.ApiClient);


                    //Armanos el modelo de correo.
                    emailTo = workflow.ApprovEmail;
                    toName = workflow.ApprovName;
                    if (string.IsNullOrEmpty(workflow.ApprovEmail) == true)
                    {
                        if (workflow.ApproverId.HasValue)
                        {
                            userAppr = UserDAO.GetUserById(workflow.ApproverId.Value);
                            emailTo = userAppr.Email;
                            toName = userAppr.FirstName;
                        }
                        else if (string.IsNullOrEmpty(fundRequest.ApprovEmail) == false)
                        {
                            emailTo = fundRequest.ApprovEmail;
                            toName = fundRequest.ApprovName;
                        }
                        else if (fundRequest.IdApprover.HasValue)
                        {
                            userAppr = UserDAO.GetUserById(fundRequest.IdApprover.Value);
                            emailTo = userAppr.Email;
                            toName = userAppr.FirstName;
                        }
                    }

                    //Recuperamos el motivo de anulación ubicado en el comentario de la factura de cancelación
                    comments = ObtenerMotivoAnulacion(slc, fundTransac.IntegrationCode) ?? "(No especificado)";

                    if (string.IsNullOrEmpty(emailTo) == false)
                    {
                        mailModel = new MailModel()
                        {
                            To = emailTo,
                            ToName = toName.ToTitleCase(),
                            From = null,
                            IdCompany = company.Id,
                            BodyMessage = new string[] {
                                            $"La solicitud con código { fundRequest.Code ?? "(No especificado)" } fue aprobada, pero ha sido anulada.",
                                            "",
                                            $"▪ Código              : { fundRequest.Code ?? "(No especificado)" }",
                                            $"▪ Nombre              : { fundRequest.Name ?? "(No especificado)" }",
                                            $"▪ Monto               : { fundRequest.FundCurr } { (fundRequest.FundCurr == company.MainCurrency ? fundRequest.FundAmnt : fundRequest.FundAmntFC).ToString("N" + company.NumberDecimal) } ",
                                            $"▪ Vencimiento         : { (fund.DueDate.HasValue ? fund.DueDate.Value.ToString("dd/MM/yyyy") : "Nunca") }",
                                            $"▪ Motivo de anulación : { comments }",
                                            "",
                                            "Accede al portal mediante el siguiente enlace para mayor información. "
                                        },
                            Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                            Subject = $"Solicitud de { fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower) } anulada",
                            TypeMessage = (int)TypeMessageEnum.tme_confirm,
                            CodStatus = null,
                            LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                            LinkReject = "",
                            TextStatus = null
                        };
                    }
                }
                else
                {

                    // Solo anulamos la transacción y armanos el modelo de correo
                    fundTransac.IdUpdUser = 0; //system
                    FundTransacDAO.DeleteFundTransac(fundTransac);

                    //// Solo anulamos el fondo y armanos el modelo de correo
                    //fund.IdUpdUser = 0; // SYSTEM
                    //FundDAO.DeleteFund(fund, ApiHelper.ApiClient);


                    userOwner = UserDAO.GetUserById(fund.IdOwnUser);
                    emailTo = userOwner.Email;
                    toName = userOwner.FirstName;

                    //Recuperamos el motivo de anulación ubicado en el comentario de la factura de cancelación
                    comments = ObtenerMotivoAnulacion(slc, fundTransac.IntegrationCode) ?? "(No especificado)";

                    mailModel = new MailModel()
                    {
                        To = emailTo,
                        ToName = toName.ToTitleCase(),
                        From = null,
                        IdCompany = company.Id,
                        BodyMessage = new string[] {
                                            $"El fondo con código { fund.FundCode ?? "(No especificado)" } fue generado, pero ha sido anulado.",
                                            "",
                                            $"▪ Código              : { fund.FundCode ?? "(No especificado)" }",
                                            $"▪ Nombre              : { fund.FundName ?? "(No especificado)" }",
                                            $"▪ Monto               : { fund.FundCurr } { (fund.FundCurr == company.MainCurrency ? fund.FundAmnt : fund.FundAmntFC).ToString("N" + company.NumberDecimal) } ",
                                            $"▪ Vencimiento         : { (fund.DueDate.HasValue ? fund.DueDate.Value.ToString("dd/MM/yyyy") : "Nunca") }",
                                            $"▪ Motivo de anulación : { comments } ",
                                            "",
                                            "Accede al portal mediante el siguiente enlace para mayor información. "
                                        },
                        Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                        Subject = $"Fondo { fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower) } anulado",
                        TypeMessage = (int)TypeMessageEnum.tme_confirm,
                        CodStatus = null,
                        LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                        LinkReject = "",
                        TextStatus = null
                    };
                }

                // Actualizamos la factura de proveedor:
                UpdatePurchaseInvoice(slc, company, int.Parse(fundTransac.IntegrationCode), "Y", "Se ha procesado la anulación de la factura de proveedor internar en SICER (se anuló la transacción en el fondo).");
                //Envío correo
                if (mailModel != null) NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private string ObtenerMotivoAnulacion(ServiceLayerConnection slc, string integrationCode)
        {
            try
            {
                var body = new QueryServiceLayerBody()
                {
                    QueryPath = "$crossjoin(PurchaseInvoices,PurchaseInvoices/DocumentLines)",
                    QueryOption = $"$expand=PurchaseInvoices($select=Comments)&$filter=PurchaseInvoices/DocEntry eq PurchaseInvoices/DocumentLines/DocEntry and PurchaseInvoices/DocumentStatus eq 'bost_Close' and PurchaseInvoices/DocumentLines/BaseEntry eq {integrationCode}"
                };
                var content = new QueryServiceLayer(slc).QueryService_PostQuery(body);
                var config = JObject.Parse(content);
                var data = (string)config["value"][0]["PurchaseInvoices"]["Comments"];

                return string.IsNullOrEmpty(data) ? null : data;
            }
            catch (Exception)
            {
                return "";
            }
        }

        void ControlDeFacturaDeProveedor(DIAPIConnection cnn, Company company, List<PurchaseInvoice> pendingCanceledInvoices)
        {
            SAPbobsCOM.JournalEntries oJournalEntry = null;
            SAPbobsCOM.Payments oVendorPayments = null;
            Fund fund;
            ExpReport expReport;
            Policy policy;
            FundTransac fundTransac;
            FundTransacDet fundTransacDet;
            MailModel mailModel = null;
            User requestUser;
            User approvUser;
            BPartner bPartner;
            TpFund tpFund;
            FundRequest fundRequest;

            string endPointUrl, queryUrl, msg;
            string methodName = "ControlDeCuentasPorPagar/ControlDeFacturaDeProveedor";

            try
            {
                int iProcesados = 0;
                foreach (var pInvoice in pendingCanceledInvoices)
                {
                    cnn.oCompany.StartTransaction();

                    try
                    {
                        var vendorPayment = GetVendorPayment(company, pInvoice.DocEntry, 18, "S");

                        // VALIDAMOS Y OBTENEMOS EL FONDO O INFORME DE GASTOS (REEMBOLSO)
                        if (string.IsNullOrEmpty(pInvoice.U_SCR_COS))
                        {
                            msg = " No se ha identificado el código de fondo / reembolso de gasto en la factura de proveedor o este no existe. ";

                            throw new Exception(msg);
                        }

                        if (pInvoice.U_SCR_TOS == "1" || pInvoice.U_SCR_TOS == "2" || pInvoice.U_SCR_TOS == "3" || pInvoice.U_SCR_TOS == "11" || pInvoice.U_SCR_TOS == "15")
                        // 1:Apertura de entrega a rendir, 2:Apertura de caja chica, 3:Apertura de vale provisional, 11:Liquidación de fondo, 15: Abono manual
                        {
                            if (!int.TryParse(pInvoice.U_SCR_COS, out int idFund))
                            {
                                var fundList = FundDAO.GetFundByCode(company.Id.ToString(), pInvoice.U_SCR_COS); // Obtenemos el fondo (caja chica, entrega a rendir, vale prov)

                                if (fundList == null || fundList.Count == 0)
                                {
                                    msg = $"(GetFundByCode) No se ha detectado un fondo con el código especificado ({pInvoice.U_SCR_COS}). ";

                                    throw new Exception(msg);
                                }
                                else if (fundList.Count > 1)
                                {
                                    msg = $"(GetFundByCode) Se ha detectado más de un fondo con el mismo código ({pInvoice.U_SCR_COS}). ";

                                    throw new Exception(msg);
                                }

                                fund = fundList.FirstOrDefault();
                            }
                            else
                            {
                                fund = FundDAO.GetFundById(idFund, true);
                            }

                            //Now we get the transac
                            //var fundTransacList = COMMON.Dao.FundTransacDAO.GetFundTransactions(
                            var fundTransacList = FundTransacDAO.GetFundTransactions(
                                idCompany: company.Id.ToString()
                                , idFund: fund.Id.ToString()
                                );

                            fundTransac = (from ft in fundTransacList
                                           where
                                           ////ft.IsIntegrated == true
                                           //ft.IsIntegrated == false
                                           //&& 
                                           ft.IntegrationType == (int)FundTransIntegrationTypeEnum.Factura_de_proveedor
                                           && ft.IntegrationCode == pInvoice.DocEntry.ToString()
                                           select ft).FirstOrDefault();

                            if (fundTransac == null)
                            {
                                msg = $" No se ha identificado la transacción correspondiente al fondo con el código especificado ({pInvoice.U_SCR_COS}). ";

                                throw new Exception(msg);
                            }

                            policy = PolicyDAO.GetPolicyById(fund.IdPolicy, true);
                            fundRequest = fund.IdFundRequest.HasValue ? FundReqDAO.GetFundRequestById(fund.IdFundRequest.Value) : null;
                            approvUser = fundRequest != null && fundRequest.IdApprover.HasValue ? UserDAO.GetUserById(fundRequest.IdApprover.Value) : null;
                            bPartner = fundRequest != null && fundRequest.IdBPartner.HasValue ? BPartnerDAO.GetBPartnerById(fundRequest.IdBPartner.Value) : null;
                            tpFund = fundRequest != null && fundRequest.IdTpFund.HasValue ? TpFundDAO.GetTpFundById(fundRequest.IdTpFund.Value) : null;
                            requestUser = UserDAO.GetUserById(fund.IdOwnUser);

                            //var lines = GetDocumentLinesOfPurchaseInvoice(pInvoice.DocEntry); /*Invoice.DocumentLines;*/
                            //var line = lines.FirstOrDefault();

                            oJournalEntry = (SAPbobsCOM.JournalEntries)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);

                            oJournalEntry.ReferenceDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.DueDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.TaxDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.Memo = fund.Comments.GetStringBySize(50);
                            oJournalEntry.TransactionCode = fund.FundType == (int)FundTypeEnum.Entrega_a_rendir ? company.TransacCode2 /*"0111"*/
                                : fund.FundType == (int)FundTypeEnum.Vale_provisional ? company.TransacCode3/*"0110"*/ : null;

                            oJournalEntry.Reference = fund.FundCode;
                            oJournalEntry.Reference2 = string.Join(" ", requestUser.FirstName, requestUser.LastName).GetStringBySize(100);
                            oJournalEntry.Reference3 = requestUser.EmployCod.GetStringBySize(27);

                            //oJournalEntry.Lines.Line_ID = 0;
                            oJournalEntry.Lines.AccountCode = policy.BridgeAccount ?? company.DefTempAccount;
                            oJournalEntry.Lines.ShortName = policy.BridgeAccount ?? company.DefTempAccount;
                            oJournalEntry.Lines.TaxDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.Lines.DueDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.Lines.VatDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.Lines.Reference1 = fund.FundCode;
                            oJournalEntry.Lines.Reference2 = requestUser.FirstName + " " + requestUser.LastName;
                            oJournalEntry.Lines.AdditionalReference = requestUser.EmployCod;
                            oJournalEntry.Lines.FCCurrency = company.MainCurrency == fund.FundCurr ? null : fund.FundCurr;
                            oJournalEntry.Lines.Debit = 0;
                            oJournalEntry.Lines.Credit = Convert.ToDouble(vendorPayment.SumApplied);
                            oJournalEntry.Lines.FCDebit = 0;
                            oJournalEntry.Lines.FCCredit = Convert.ToDouble(vendorPayment.AppliedFC);

                            //if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                            //{
                            //    journalEntryLines.U_MSS_ABOR = approvUser != null ? approvUser.AliasName : null;
                            //    journalEntryLines.U_MSS_CDSN = bPartner != null ? bPartner.CardCode : null;
                            //    journalEntryLines.U_MSS_NMSN = bPartner != null ? bPartner.CardName : null;
                            //    journalEntryLines.U_MSS_TPGT = fundRequest == null ? null : fundRequest.FundType == (int)FundRequestTypeEnum.Vale_provisional ? "GC" : "GE";
                            //    journalEntryLines.U_MSS_NROS = fundRequest != null ? fundRequest.OrderCode + "-" + fundRequest.OrderName : null;
                            //    journalEntryLines.U_MSS_NROPF = tpFund != null ? tpFund.TpFundCode : null;
                            //    journalEntryLines.U_MSS_PRFD = fundRequest == null ? null : fundRequest.IdTpFund.HasValue ? "Y" : fund.FundType == (int)FundTypeEnum.Vale_provisional ? "N" : null;
                            //}

                            oJournalEntry.Lines.Add();


                            //oJournalEntry.Lines.Line_ID = 1;
                            oJournalEntry.Lines.AccountCode = fund.AccountCode.Trim();
                            oJournalEntry.Lines.ShortName = (fund.FundType == (int)FundTypeEnum.Caja_chica) ? null : pInvoice.CardCode;
                            oJournalEntry.Lines.TaxDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.Lines.DueDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.Lines.VatDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                            oJournalEntry.Lines.Reference1 = fund.FundCode;
                            oJournalEntry.Lines.Reference2 = requestUser.FirstName + " " + requestUser.LastName;
                            oJournalEntry.Lines.AdditionalReference = requestUser.EmployCod;
                            oJournalEntry.Lines.FCCurrency = company.MainCurrency == fund.FundCurr ? null : fund.FundCurr;
                            oJournalEntry.Lines.Debit = Convert.ToDouble(vendorPayment.SumApplied);
                            oJournalEntry.Lines.Credit = 0;
                            oJournalEntry.Lines.FCDebit = Convert.ToDouble(vendorPayment.AppliedFC);
                            oJournalEntry.Lines.FCCredit = 0;

                            if (policy.CashFlowItem.HasValue && (fund.FundType == (int)FundTypeEnum.Caja_chica))
                            {
                                oJournalEntry.Lines.PrimaryFormItems.CashFlowLineItemID = policy.CashFlowItem.Value;
                                oJournalEntry.Lines.PrimaryFormItems.AmountLC = Convert.ToDouble(vendorPayment.SumApplied);
                                oJournalEntry.Lines.PrimaryFormItems.AmountFC = Convert.ToDouble(vendorPayment.AppliedFC);
                                oJournalEntry.Lines.PrimaryFormItems.JDTLineId = 1;
                            }

                            oJournalEntry.Lines.Add();

                            // Creamos el asiento que reclasifica el importe de la cuenta puente a la definitiva.
                            if (oJournalEntry.Add() != 0)
                            {
                                cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                                errorMessage = ($"[DI.API.Exception] (CreateJournalEntry) :: Fondo N° {fund.FundCode} :: [{errorCode}] {errorMessage}");
                                throw new Exception(errorMessage);
                            }
                            else
                            {
                                var docEntry = cnn.oCompany.GetNewObjectKey();

                                fundTransacDet = new FundTransacDet()
                                {
                                    IdFundTransac = fundTransac.Id,
                                    IntegrationDate = DateTime.Now,
                                    IntegrationCode = docEntry,
                                    IntegrationType = (int)FundTransDetIntegrationTypeEnum.Registro_en_el_diario,
                                    IdExpense = null,
                                    IdExpReport = null,
                                    CreatedAt = DateTime.Now,
                                    IdCreaUser = 0,
                                    IsDeleted = false
                                };

                                SICER.EXT.TOSCR.Libreria.Dao.FundTransacDAO.CreateFundTransacDet(fundTransacDet);

                                fundTransac.AccountCode = vendorPayment.TrsfrAcct;
                                fundTransac.TransCurr = vendorPayment.DocCurr;
                                fundTransac.TransDate = vendorPayment.TrsfrDate ?? DateTime.Today;
                                fundTransac.TransRate = vendorPayment.DocRate;

                                fundTransac.PaymentMethod = (int)FundTransPaymentMethodEnum.Transferencia;
                                fundTransac.OperationCode = vendorPayment.TrsfrRef;
                                fundTransac.Debit = vendorPayment.SumApplied;
                                fundTransac.Credit = 0;
                                fundTransac.FCDebit = vendorPayment.AppliedFC;
                                fundTransac.FCCredit = 0;
                                fundTransac.TransAmnt = vendorPayment.SumApplied;
                                fundTransac.FCTransAmnt = vendorPayment.AppliedFC;
                                fundTransac.Comment = vendorPayment.Comments.GetStringBySize(250);
                                fundTransac.IsIntegrated = true;
                                //fundTransac.IntegrationDate = DateTime.Now;
                                //fundTransac.IntegrationCode = pInvoice.DocEntry.ToString();
                                fundTransac.PaymentDocEntry = vendorPayment.DocEntry.ToString();
                                //fundTransac.IsDeleted = false;
                                fundTransac.UpdateAt = DateTime.Now;
                                fundTransac.IdUpdUser = 0;

                                fundTransacDet = new FundTransacDet()
                                {
                                    IdFundTransac = fundTransac.Id,
                                    IntegrationDate = DateTime.Now,
                                    IntegrationCode = vendorPayment.DocEntry.ToString(),
                                    IntegrationType = (int)FundTransDetIntegrationTypeEnum.Pago_efectuado,
                                    IdExpense = null,
                                    IdExpReport = null,
                                    CreatedAt = DateTime.Now,
                                    IdCreaUser = 0,
                                    IsDeleted = false
                                };

                                //SICER.EXT.TOSCR.Libreria.Dao.FundTransacDAO.CreateFundTransacDet(fundTransacDet);
                                //COMMON.Dao.FundTransacDAO.UpdateFundTransac(fundTransac);

                                FundTransacDAO.CreateFundTransacDet(fundTransacDet);
                                FundTransacDAO.UpdateFundTransac(fundTransac);

                                if (pInvoice.U_SCR_TOS == "1" || pInvoice.U_SCR_TOS == "2" || pInvoice.U_SCR_TOS == "3")
                                {
                                    fund.Status = (int)FundStatusEnum.Aperturado;
                                    fund.IdUpdUser = 0;
                                    FundDAO.UpdateFund(fund);
                                    //fund = FundDAO.UpdateFund(fund);
                                }
                            }

                            // TODO: Envío de correos - Hacerlo asíncrono.
                            try
                            {
                                if (pInvoice.U_SCR_TOS == "1" || pInvoice.U_SCR_TOS == "2" || pInvoice.U_SCR_TOS == "3") // MENSAJE POR APERTURA DE FONDO
                                {
                                    mailModel = new MailModel()
                                    {
                                        To = requestUser.Email,
                                        ToName = requestUser.FirstName.ToTitleCase(),
                                        From = null,
                                        IdCompany = company.Id,
                                        BodyMessage = new string[] {
                                            fundRequest != null ? $"El importe de su solicitud con código \"{fundRequest.Code}\" ha sido procesado.": "",
                                            "",
                                            "Se le ha asignado un nuevo fondo de tipo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower) + ".",
                                            "",
                                            "▪ Código           : " + fund.FundCode ?? "(No especificado)",
                                            "▪ Nombre           : " + fund.FundName ?? "(No especificado)",
                                            "▪ Monto disponible : " + string.Format("{0} {1}", fund.FundCurr, (fund.FundCurr == company.MainCurrency ? vendorPayment.SumApplied : vendorPayment.AppliedFC).ToString("N" + company.NumberDecimal)),
                                            "▪ Vencimiento      : " + (fund.DueDate.HasValue ? fund.DueDate.Value.ToString("dd/MM/yyyy") : "Nunca"),
                                            "▪ Estado           : " + Enum.GetName(typeof(FundStatusEnum), fund.Status).Replace("_", " "),
                                            "",
                                            "Accede al portal mediante el siguiente enlace para mayor información. "
                                        },
                                        Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                                        Subject = "Confirmación de apertura de fondo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower),
                                        TypeMessage = (int)TypeMessageEnum.tme_confirm,
                                        CodStatus = null,
                                        LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                                        LinkReject = "",
                                        TextStatus = null
                                    };
                                }
                                else // MENSAJE POR CUALQUIER OTRO TIPO DE ABONO REALIZADO
                                {
                                    //fund = FundDAO.GetFundById(fundTransac.IdFund, true);
                                    mailModel = new MailModel()
                                    {
                                        To = requestUser.Email,
                                        ToName = requestUser.FirstName.ToTitleCase(),
                                        From = null,
                                        IdCompany = company.Id,
                                        BodyMessage = new string[] {
                                            $"Un nuevo abono en su fondo con código {fund.FundCode} ha sido efectuado. ",
                                            "",
                                            "▪ Nombre del fondo     : " + fund.FundName ?? "(No especificado)",
                                            "▪ Importe abonado      : " + string.Format("{0} {1}", fund.FundCurr, (fund.FundCurr == company.MainCurrency ? vendorPayment.SumApplied : vendorPayment.AppliedFC).ToString("N" + company.NumberDecimal)),
                                            "▪ Fecha de operación   : " + (vendorPayment.TrsfrDate ?? DateTime.Today).ToString("dd/MM/yyyy"),
                                            "▪ Referencia           : " + vendorPayment.TrsfrRef ?? "(No especificado)",
                                            "",
                                            "Accede al portal mediante el siguiente enlace para mayor información. "
                                        },
                                        Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                                        Subject = "Confirmación de nuevo abono al fondo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower),
                                        TypeMessage = (int)TypeMessageEnum.tme_confirm,
                                        CodStatus = null,
                                        LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                                        LinkReject = "",
                                        TextStatus = null
                                    };
                                }
                            }
                            catch (Exception) { }
                        }
                        else if (pInvoice.U_SCR_TOS == "14")
                        { // 14:Abono por rendición

                            if (!int.TryParse(pInvoice.U_SCR_COS, out int idFund))
                            {
                                var fundList = FundDAO.GetFundByCode(company.Id.ToString(), pInvoice.U_SCR_COS); // Obtenemos el fondo (caja chica, entrega a rendir, vale prov)

                                if (fundList == null || fundList.Count == 0)
                                {
                                    msg = ($"(GetFundByCode) No se ha detectado un fondo con el código especificado ({pInvoice.U_SCR_COS}). ");

                                    throw new Exception(msg);
                                }
                                else if (fundList.Count > 1)
                                {
                                    msg = ($"(GetFundByCode) Se ha detectado más de un fondo con el mismo código ({pInvoice.U_SCR_COS}). ");

                                    throw new Exception(msg);
                                }

                                fund = fundList.FirstOrDefault();
                            }
                            else
                            {
                                fund = FundDAO.GetFundById(idFund, true);
                            }

                            requestUser = UserDAO.GetUserById(fund.IdOwnUser);

                            //Now we get the transac
                            //var fundTransacList = COMMON.Dao.FundTransacDAO.GetFundTransactions(
                            var fundTransacList = FundTransacDAO.GetFundTransactions(
                                idCompany: company.Id.ToString()
                                , idFund: fund.Id.ToString()
                                );

                            fundTransac = (from ft in fundTransacList
                                           where
                                           //ft.IsIntegrated == true
                                           //&& 
                                           ft.IntegrationType == (int)FundTransIntegrationTypeEnum.Factura_de_proveedor
                                           && ft.IntegrationCode == pInvoice.DocEntry.ToString()
                                           select ft).FirstOrDefault();

                            if (fundTransac == null)
                            {
                                msg = ($" No se ha identificado la transacción correspondiente al fondo con el código especificado ({pInvoice.U_SCR_COS}). ");

                                throw new Exception(msg);
                            }

                            //if (pInvoice.U_SCR_TOS == "14") // Si es "ABONO POR RENDICIÓN", deberá utilizarse la cuenta asociada por el pago a cuenta. Esto se deberá obtener desde el pago efectuado
                            //{
                            // Recuperamos los gastos relacionados al informe de gastos: 
                            var expenses = ExpenseDAO.GetExpensesByIdExpReport(fundTransac.IdExpReport.Value).OrderByDescending(x => x.Id).ToList();

                            // Recuperamos solo el último de la lista porque se procesaron en SAP de forma ascendente. El último (en teoría) tiene el pago a cuenta
                            var fundtransacDets = new List<FundTransacDet>();
                            foreach (var item in expenses)
                            {
                                var funTransacDets = FundTransacDAO.GetFundTransacDetails(idExpense: item.Id.ToString()
                                , idExpReport: item.IdExpReport.Value.ToString()
                                , integrationType: "2" // Pago recibido
                                );
                                var ftd = funTransacDets.FirstOrDefault();
                                if (ftd != null)
                                {
                                    fundtransacDets.Add(ftd);
                                }
                            }

                            var funcTransacDet = fundtransacDets.OrderByDescending(x => x.IntegrationDate).FirstOrDefault();

                            //Obtenemos el pago recibido 
                            var docEntry = int.Parse(funcTransacDet.IntegrationCode ?? "0"); // Id del pago recibido
                            //iResponse = new JournalEntryDAO(cnn).GetJournalEntryIncomingPayment(docEntry, "JdtNum");

                            //endPointUrl = SICER.EXT.TOSCR.Libreria.UriColl.ASL.aODataSAPApi.GetUriBaseAddress_oDATA().AbsoluteUri;
                            endPointUrl = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData")+ "oDataSb1M/";
                            queryUrl = "/IncomingPayments?$select=TransId&$filter=DocEntry eq " + docEntry;

                            var result = JObject.Parse(ApiHelper.Get(string.Join(endPointUrl, queryUrl)));
                            int iJdtNum;
                            if ((int)result["odatacount"] <= 0)
                            {
                                throw new Exception("No se ha podido recuperar el asiento del pago efectuado relacionado al abono por rendición.");
                            }
                            else
                            {
                                iJdtNum = (int)result["value"][0]["TransId"];

                                //Registramos un nuevo pago efectuado al cliente por la devolución
                                oVendorPayments = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);

                                //oVendorPayments.Series = null;
                                oVendorPayments.CardCode = requestUser.EmployCod;
                                oVendorPayments.DocType = SAPbobsCOM.BoRcptTypes.rSupplier; // "rSupplier";
                                oVendorPayments.DocDate = DateTime.Today;
                                oVendorPayments.TaxDate = DateTime.Today;
                                oVendorPayments.DueDate = DateTime.Today;
                                oVendorPayments.DocCurrency = vendorPayment.DocCurr;
                                oVendorPayments.DocRate = Convert.ToDouble(vendorPayment.DocRate);
                                oVendorPayments.CashAccount = company.DefTempAccount;
                                oVendorPayments.CashSum = Convert.ToDouble(vendorPayment.SumApplied);
                                oVendorPayments.Remarks = "";
                                oVendorPayments.JournalRemarks = "";

                                oVendorPayments.Invoices.DocEntry = iJdtNum;
                                oVendorPayments.Invoices.InvoiceType = SAPbobsCOM.BoRcptInvTypes.it_Receipt;
                                oVendorPayments.Invoices.DiscountPercent = 0;
                                oVendorPayments.Invoices.DocLine = 2;
                                oVendorPayments.Invoices.InstallmentId = 1;
                                oVendorPayments.Invoices.SumApplied = Convert.ToDouble(vendorPayment.SumApplied);
                                oVendorPayments.Invoices.AppliedFC = Convert.ToDouble(vendorPayment.AppliedFC);

                                oVendorPayments.Invoices.Add();

                                #region Campos de usuario - SICER
                                oVendorPayments.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                                oVendorPayments.UserFields.Fields.Item("U_SCR_COS").Value = fund.FundCode ?? fund.Id.ToString();
                                oVendorPayments.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                                oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = "14"; // Abono por rendición
                                #endregion

                                #region Campos de usuario - Localización
                                if (company.IsMSSLocalization)
                                {
                                    oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                                }
                                #endregion

                                if (oVendorPayments.Add() != 0)
                                {
                                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                                    errorMessage = $"[DI.API.Exception] (CreateVendorPayment) :: Fondo N° {fund.FundCode} :: [{errorCode}] {errorMessage}";

                                    throw new Exception(errorMessage);
                                }
                            }

                            if (!fundTransac.IsIntegrated)
                            {
                                fundTransac.IdUpdUser = ((fundTransac.IdUpdUser ?? -1) == -1 ? 0 : fundTransac.IdUpdUser);
                                fundTransac.IsIntegrated = true;
                                FundTransacDAO.UpdateFundTransac(fundTransac);
                                //COMMON.Dao.FundTransacDAO.UpdateFundTransac(fundTransac);
                            }

                            expReport = ExpReportDAO.GetExpReportById(fundTransac.IdExpReport.Value);

                            mailModel = new MailModel()
                            {
                                To = requestUser.Email,
                                ToName = requestUser.FirstName.ToTitleCase(),
                                From = null,
                                IdCompany = company.Id,
                                BodyMessage = new string[] {
                                            "El abono por el excedente especificado en el informe de gastos relacionado a su fondo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower) + " ha sido procesado.",
                                            "",
                                            "▪ Código de informe    : " + expReport.ReportNbr ?? "(No especificado)",
                                            "▪ Código de fondo      : " + fund.FundCode ?? "(No especificado)",
                                            "▪ Importe abonado      : " + string.Format("{0} {1}", fund.FundCurr, (fund.FundCurr == company.MainCurrency ? vendorPayment.SumApplied : vendorPayment.AppliedFC).ToString("N" + company.NumberDecimal)),
                                            "▪ Fecha de operación   : " + (vendorPayment.TrsfrDate ?? DateTime.Today).ToString("dd/MM/yyyy"),
                                            "▪ Referencia           : " + vendorPayment.TrsfrRef ?? "(No especificado)",
                                            "",
                                            "Accede al portal mediante el siguiente enlace para mayor información. "
                                        },
                                Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                                Subject = "Confirmación de abono por rendición de fondo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower),
                                TypeMessage = (int)TypeMessageEnum.tme_confirm,
                                CodStatus = null,
                                LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                                LinkReject = "",
                                TextStatus = null
                            };
                        }
                        else if (pInvoice.U_SCR_TOS == "7") // 7: Reembolso de gasto
                        {
                            if (!int.TryParse(pInvoice.U_SCR_COS, out int idExpReport))
                            {
                                var reportList = ExpReportDAO.GetExpReports(idCompany: company.Id, reportNbr: pInvoice.U_SCR_COS); // Obtenemos el fondo (caja chica, entrega a rendir, vale prov)

                                if (reportList == null || reportList.Count == 0)
                                {
                                    msg = $"(GetExpReports) No se ha detectado un informe de gastos con el código especificado ({pInvoice.U_SCR_COS}). ";
                                    throw new Exception(msg);
                                }
                                else if (reportList.Count > 1)
                                {
                                    msg = $"(GetExpReports) Se ha detectado más de un informe de gasto con el mismo código ({pInvoice.U_SCR_COS}). ";
                                    throw new Exception(msg);
                                }

                                expReport = reportList.FirstOrDefault();
                            }
                            else
                            {
                                expReport = ExpReportDAO.GetExpReportById(idExpReport, true);
                            }

                            requestUser = UserDAO.GetUserById(expReport.IdRequestUser);

                            try
                            {
                                mailModel = new MailModel()
                                {
                                    To = requestUser.Email,
                                    ToName = requestUser.FirstName.ToTitleCase(),
                                    From = null,
                                    IdCompany = company.Id,
                                    BodyMessage = new string[] {
                                        $"El reembolso de gastos con código {expReport.ReportNbr} ha sido procesado.",
                                        "",
                                        "▪ Título del informe   : " + expReport.Title ?? "(No especificado)",
                                        "▪ Importe total        : " + string.Format("{0} {1}", expReport.Currency, expReport.ReportTotal.ToString("N" + company.NumberDecimal)),
                                        "▪ Importe abonado      : " + string.Format("{0} {1}", expReport.Currency, (expReport.Currency == company.MainCurrency ? vendorPayment.SumApplied : vendorPayment.AppliedFC).ToString("N" + company.NumberDecimal)),
                                        "▪ Fecha de operación   : " + (vendorPayment.TrsfrDate ?? DateTime.Today).ToString("dd/MM/yyyy"),
                                        "▪ Referencia           : " + vendorPayment.TrsfrRef ?? "(No especificado)",
                                        "",
                                        "Accede al portal mediante el siguiente enlace para mayor información. "
                                    },
                                    Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                                    Subject = "Confirmación de abono por reembolso de gastos",
                                    TypeMessage = (int)TypeMessageEnum.tme_confirm,
                                    CodStatus = null,
                                    LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                                    LinkReject = "",
                                    TextStatus = null
                                };

                            }
                            catch (Exception) { }
                        }
                        else
                        {
                            throw new Exception("Tipo de operación no implementado (pInvoice.U_SCR_TOS).");
                        }

                        // Actualizamos la factura de proveedor:
                        UpdatePurchaseInvoice(cnn, company, pInvoice.DocEntry, "Y");
                        if (mailModel != null) NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);

                        iProcesados++;

                        if (cnn.oCompany.InTransaction)
                            cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                    }
                    catch (WebException we)
                    {
                        HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                        StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                        var js = new JavaScriptSerializer();
                        SrvException error = js.Deserialize<SrvException>(reader.ReadToEnd());

                        if (error != null)
                        {
                            msg = $"[{error.Capa}.Exception] (RegistrerFundTransac / CreateFundTransacDet) {error.Descripcion}";
                        }
                        else
                        {
                            msg = " (RegistrerFundTransac / CreateFundTransacDet) Error desconocido mientras se actualizaba el fundTransac.";
                        }

                        try
                        {
                            UpdatePurchaseInvoice(cnn, company, pInvoice.DocEntry, "Y", msg);
                        }
                        catch (Exception e)
                        {
                            Logger.LoggerInstance().LogError(e, methodName, string.Empty, Environment.MachineName, string.Empty);
                        }

                        if (cnn.oCompany.InTransaction)
                            cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                    }
                    catch (Exception ex)
                    {
                        msg = "[PurchaseInvoice N° " + pInvoice.DocEntry + "] " + ex.Message;
                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);

                        try
                        {
                            UpdatePurchaseInvoice(cnn, company, pInvoice.DocEntry, "Y", ex.Message);
                        }
                        catch (Exception e)
                        {
                            Logger.LoggerInstance().LogError(e, methodName, string.Empty, Environment.MachineName, string.Empty);
                        }

                        if (cnn.oCompany.InTransaction)
                            cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                    }
                    finally
                    {
                        cnn.ReleaseComObject(oJournalEntry);
                        oJournalEntry = null;
                    }
                }

            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }

        private void CancelVendorPayment(ServiceLayerConnection slc, VendorPayments vendorPayments)
        {
            string methodName = "ControlDecuentasPorPagar/CancelVendorPayment";
            try
            {
                if (vendorPayments != null && vendorPayments.DocEntry != 0)
                {
                    var iResponse = new VendorPaymentDAO(slc).CancelVendorPayment(vendorPayments.DocEntry);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                    {
                        throw new Exception($"[ServiceLayer.Exception] (CancelVendorPayment) :: {new ExceptionHandler(iResponse.Content).ErrorMessage}");
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LoggerInstance().LogError(e, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }

        private void UpdatePurchaseInvoice(ServiceLayerConnection slc, Company company, int docEntry, string sMigrado, string message = "")
        {
            // Solo se envían los campos a actualizar. No se reenvía la factura completa: el Service Layer devuelve
            // las fechas en UTC ("...T00:00:00Z") y al reenviarlas se corren un día, lo que SAP rechaza en una
            // factura cerrada ([OPCH.DocDueDate] Field cannot be updated) y deja la factura sin marcar.
            var fields = new Dictionary<string, object>
            {
                { "U_SCR_MGD", sMigrado },
                { "U_SCR_MMI", message }
            };
            if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
            {
                fields.Add("U_MSS_WRE_Migrado", sMigrado);
            }

            bool success = new PurchaseInvoiceDAO(slc).UpdatePurchaseInvoiceFields(docEntry, fields, out string errorMessage);
            if (success == false)
            {
                throw new Exception(errorMessage);
            }
        }

        private void UpdatePurchaseInvoice(DIAPIConnection cnn, Company company, int docEntry, string sMigrado, string message = "")
        {
            string msg;
            // Obtenemos y actualizamos la factura de proveedor
            SAPbobsCOM.Documents oPurchaseInvoice = (SAPbobsCOM.Documents)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseInvoices);

            if (!oPurchaseInvoice.GetByKey(docEntry))
            {
                msg = $"[DI.API.Exception] (GetPurchaseInvoice) :: No se ha identificado la factura para la actualización";
                throw new System.Exception(msg);
            }

            oPurchaseInvoice.UserFields.Fields.Item("U_SCR_MGD").Value = sMigrado;
            oPurchaseInvoice.UserFields.Fields.Item("U_SCR_MMI").Value = message;

            if (oPurchaseInvoice.Update() != 0)
            {
                cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                errorMessage = $"[DI.API.Exception] (UpdatePurchaseInvoice) :: [{errorCode}] {errorMessage}";

                throw new System.Exception(errorMessage);
            }
        }

        private void CancelJournalEntry(ServiceLayerConnection slc, JournalEntries journalEntry)
        {
            string methodName = "ControlDeCuentasPorPagar/CancelJournalEntry";
            try
            {
                if (journalEntry != null && journalEntry.JdtNum != 0)
                {
                    var iResponse = new JournalEntryDAO(slc).CancelJournalEntry(journalEntry.JdtNum.Value);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                    {
                        throw new Exception($"[ServiceLayer.Exception] (CancelJournalEntry) :: {new ExceptionHandler(iResponse.Content).ErrorMessage}");
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LoggerInstance().LogError(e, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }

        private void UpdateCreditNote(ServiceLayerConnection slc, Company company, int docEntry, string sMigrado, string message = "")
        {
            var creditNote = GetCreditNote(slc, docEntry);

            if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
            {
                creditNote.U_MSS_WRE_Migrado = sMigrado;
            }

            creditNote.U_SCR_MGD = sMigrado;
            creditNote.U_SCR_MMI = message;

            var iResponse = new CreditNoteDAO(slc).UpdateCreditNote(creditNote);
            if (iResponse.StatusCode != HttpStatusCode.NoContent)
            {
                throw new Exception($"[ServiceLayer.Exception] (UpdateCreditNotes) :: {new ExceptionHandler(iResponse.Content).ErrorMessage}");
            }
        }

        private CreditNotes GetCreditNote(ServiceLayerConnection slc, int docEntry)
        {
            var iResponse = new CreditNoteDAO(slc).GetCreditNote(docEntry.ToString());
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                throw new Exception( $"[ServiceLayer.Exception] (GetCreditNotes) :: {new ExceptionHandler(iResponse.Content).ErrorMessage}");                
            }

            return new JavaScriptSerializer().Deserialize<CreditNotes>(iResponse.Content);
        }

        private void CommitTpBalanceProcessCore(Company company, TpFund tpFund, bool commit /*¿Comprometer? True, false*/, bool updateTpfund, decimal dCommitBalance, string currCode, decimal dExchangeRate = 0)
        {
            //IRestResponse restResponse;
            //string url = oFunds.GetUriBaseAddress().AbsoluteUri;
            try
            {
                TpFundGetCommitTpBalanceModel tpFundM = new TpFundGetCommitTpBalanceModel()
                {
                    idTpFund = tpFund.Id.ToString(),
                    commitBalance = dCommitBalance.ToString(),
                    currCode = currCode,
                    exchangeRate = dExchangeRate.ToString()
                };

                if (commit) /*¿Comprometer? True, false */
                {

                    TpFundDAO.CommitTpBalance(tpFundM);
                    //restResponse = RestCall.makeRequest(url + string.Format("tpFund/commit?id={0}&commitBalance={1}&currCode={2}&exchangeRate={3}", tpFund.Id.ToString(),
                    //    dCommitBalance.ToString(), currCode, dExchangeRate.ToString()), Method.POST);

                }
                else
                {
                    TpFundDAO.UncommitTpBalance(tpFundM);
                    //restResponse = RestCall.makeRequest(url + string.Format("tpFund/uncommit?id={0}&commitBalance={1}&currCode={2}&exchangeRate={3}", tpFund.Id.ToString(),
                    //   dCommitBalance.ToString(), currCode, dExchangeRate.ToString()), Method.POST);
                }
            }catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
            

            //if (restResponse.StatusCode == HttpStatusCode.OK) { }
            //else throw new Exception(restResponse.Content);
        }

    }

    internal class SrvException
    {
        public string Capa { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }
}
