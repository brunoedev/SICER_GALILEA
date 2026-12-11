using log4net;
using SICER.COMMON.Dao;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.Domains;
using SICER.COMMON.Enums.Others;
using SICER.COMMON.Extensions;
using SICER.COMMON.SAP.DIAPI;
using SICER.COMMON.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSAP.Procesos
{
    class MigrarTpFundTransacs : Useful
    {
        static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public MigrarTpFundTransacs()
        {
            List<TpFundTransac> tpFundTransacs;
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    if (!company.ActTpFundMaint) continue;

                    tpFundTransacs = TpFundTransacDAO.GetPendentsTpFundTransactions(company.Id);
                    if (tpFundTransacs == null || tpFundTransacs.Count <= 0) continue;

                    using (var cnn = new DIAPIConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw,
                        company.SAPuserDB, company.SAPpassDB, company.DBType, company.SAPdbServer, company.SAPLicenseServer))
                    {
                        ProcessTpFundTransacInSAP(cnn, company, tpFundTransacs);
                    }
                }
            }
            catch (System.Exception ex)
            {
                var msg = $"[MigrarTpFundTransac][System.Exception] Message: { ex.Message } ";
                
                log.Info(msg);
            }
        }

        private void ProcessTpFundTransacInSAP(DIAPIConnection cnn, Company company, List<TpFundTransac> tpFundTransacs)
        {
            TpFundTransac tpFundTransac;

            foreach (var ft in tpFundTransacs)
            {
                tpFundTransac = ft;
                try
                {
                    switch ((TpFundTransSubTypeEnum)tpFundTransac.TransSubType)
                    {
                        case TpFundTransSubTypeEnum.Ninguno:
                            break;
                        case TpFundTransSubTypeEnum.Apertura:
                            if (tpFundTransac.TransType == (int)FundTransTypeEnum.Abono)
                            {
                                Abono(cnn, company, tpFundTransac);
                            }
                            break;
                        case TpFundTransSubTypeEnum.Transferencia_de_fondo:
                            break;
                        case TpFundTransSubTypeEnum.Transferencia_entre_fondos:
                            break;
                        case TpFundTransSubTypeEnum.Devolución:
                            if (tpFundTransac.TransType == (int)FundTransTypeEnum.Cargo)
                            {
                                DevoluciónDeFondo(cnn, company, tpFundTransac);
                            }
                            break;
                        case TpFundTransSubTypeEnum.Compensación:
                            break;
                        case TpFundTransSubTypeEnum.Gastos_de_clientes:
                            CargoPorRendicion(cnn, company, tpFundTransac);
                            break;
                        case TpFundTransSubTypeEnum.Clausura:
                            break;
                        default:
                            break;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    log.Info(ex.Message);
                    continue;
                }
            }
        }

        private void DevoluciónDeFondo(DIAPIConnection cnn, Company company, TpFundTransac tpFundTransac)
        {
            SAPbobsCOM.Documents oCreditNote = null;
            TpFund tpFund;
            BPartner bPartner;
            Policy policy;
            User user;
            decimal transRate = 0;
            ServiceActivity activity = null;
            try
            {
                tpFund = TpFundDAO.GetTpFundById(tpFundTransac.IdTpFund, true);
                bPartner = tpFund.BPartner == null ? BPartnerDAO.GetBPartnerById(tpFund.IdBPartner, true) : tpFund.BPartner;
                user = UserDAO.GetUserById(tpFundTransac.IdCreaUser);

                if (tpFund.FundCurr != tpFundTransac.TransCurr
                            && (!tpFundTransac.TransRate.HasValue || tpFundTransac.TransRate.Value == 0))
                {
                    transRate = GetCurrencyRate(cnn
                        , tpFundTransac.TransCurr == company.MainCurrency ? tpFund.FundCurr : tpFundTransac.TransCurr
                        , tpFundTransac.TransDate);
                }
                else
                {
                    transRate = (tpFundTransac.TransRate ?? 0);
                }

                cnn.oCompany.StartTransaction();

                // Validar la configuración "ActPaymntAssess" para saber si activar la lógica para la evaluación de pago (Pagos masivos) 
                if (company.ActPaymntAssess)
                {
                    if (string.IsNullOrEmpty(tpFundTransac.PaymentDocEntry))
                    {
                        policy = PolicyDAO.GetPolicyById(tpFund.IdPolicy); // Para obtener la cuenta puente

                        var LCTransAmnt = tpFundTransac.TransAmnt == 0 && tpFundTransac.FCTransAmnt != 0 ?
                            Useful.ConvertToLocalCurr(tpFundTransac.FCTransAmnt, tpFundTransac.TransRate, company.NumberDecimal) : tpFundTransac.TransAmnt;


                        oCreditNote = (SAPbobsCOM.Documents)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oCreditNotes);
                        if (company.DefDocSeries1.HasValue) oCreditNote.Series = company.DefDocSeries1.Value /*136*/;
                        oCreditNote.CardCode = bPartner.CardCode;
                        oCreditNote.DocDate = tpFundTransac.TransDate;
                        oCreditNote.DocDueDate = tpFundTransac.TransDate;
                        oCreditNote.TaxDate = tpFundTransac.TransDate;
                        oCreditNote.DocCurrency = tpFundTransac.TransCurr;
                        oCreditNote.DocType = SAPbobsCOM.BoDocumentTypes.dDocument_Service;
                        oCreditNote.DocRate = Convert.ToDouble(tpFundTransac.TransRate.HasValue && tpFundTransac.TransRate.Value != 0 ? tpFundTransac.TransRate.Value : 1); // No debe ser cero                                           
                        oCreditNote.DocTotal = Convert.ToDouble(LCTransAmnt);
                        oCreditNote.DocTotalFc = Convert.ToDouble(tpFundTransac.FCTransAmnt);
                        oCreditNote.Comments = tpFundTransac.Comment;
                        oCreditNote.ControlAccount = company.MainCurrency == tpFundTransac.TransCurr ? company.DefAccount1 /*"46998034"*/ : company.DefAccount2/*"46998035"*/;
                        oCreditNote.JournalMemo = tpFundTransac.Comment.GetStringBySize(50);
                        oCreditNote.FolioPrefixString = GetFolioPrefFromString(tpFund.TpFundCode);
                        oCreditNote.FolioNumber = GetFolioNumFromString(tpFund.TpFundCode);
                        oCreditNote.Indicator = "DI";
                        oCreditNote.NumAtCard = tpFund.TpFundCode.GetStringBySize(100);

                        //CAMPOS DE USUARIO
                        oCreditNote.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                        oCreditNote.UserFields.Fields.Item("U_SCR_TOS").Value = tpFund.TpFundType == (int)TpFundTypeEnums.Caja_chica ? "4" : tpFund.TpFundType == (int)TpFundTypeEnums.Abono_en_exceso ? "5" : null;
                        oCreditNote.UserFields.Fields.Item("U_SCR_COS").Value = tpFund.TpFundCode;
                        oCreditNote.UserFields.Fields.Item("U_SCR_MGD").Value = "N";

                        //Localización
                        oCreditNote.UserFields.Fields.Item("U_MSSL_TOP").Value = "99";
                        oCreditNote.UserFields.Fields.Item("U_MSSL_TDO").Value = "DI";
                        oCreditNote.UserFields.Fields.Item("U_MSSL_SDO").Value = GetFolioPrefFromString(tpFund.TpFundCode);
                        oCreditNote.UserFields.Fields.Item("U_MSSL_CDO").Value = GetFolioNumFromString(tpFund.TpFundCode).ToString();
                        oCreditNote.UserFields.Fields.Item("U_MSSL_FDO").Value = tpFund.CreatedAt;
                        oCreditNote.UserFields.Fields.Item("U_MSSL_FPC").Value = GetFolioPrefFromString(tpFund.TpFundCode);
                        oCreditNote.UserFields.Fields.Item("U_MSSL_FNC").Value = GetFolioNumFromString(tpFund.TpFundCode).ToString();

                        if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                        {
                            oCreditNote.UserFields.Fields.Item("U_MSS_WRE_Migrado").Value = "N";
                            oCreditNote.UserFields.Fields.Item("U_MSS_TPGT").Value = "GC";
                            oCreditNote.UserFields.Fields.Item("U_MSS_SLPU").Value = user != null ? user.AliasName : "";
                            oCreditNote.UserFields.Fields.Item("U_MSS_APPU").Value = user != null ? user.AliasName : "";
                            oCreditNote.UserFields.Fields.Item("U_MSS_CDSN").Value = bPartner.CardCode;
                            oCreditNote.UserFields.Fields.Item("U_MSS_NMSN").Value = bPartner.CardName;
                            oCreditNote.UserFields.Fields.Item("U_MSS_CDOS").Value = tpFund.OrderCode + "-" + tpFund.OrderName;
                            oCreditNote.UserFields.Fields.Item("U_MSS_NROPF").Value = tpFund.TpFundCode;
                            oCreditNote.UserFields.Fields.Item("U_MSS_NREQ").Value = tpFund.TpFundCode;
                            oCreditNote.UserFields.Fields.Item("U_MSS_PRFD").Value = "Y";
                            oCreditNote.UserFields.Fields.Item("U_MSS_MNPF").Value = tpFund.FundCurr;
                            oCreditNote.UserFields.Fields.Item("U_MSS_ABOR").Value = tpFund.EmployName;
                        }

                        oCreditNote.Lines.Price = Convert.ToDouble(company.MainCurrency == tpFundTransac.TransCurr ? tpFundTransac.TransAmnt : tpFundTransac.FCTransAmnt);
                        oCreditNote.Lines.Currency = tpFundTransac.TransCurr;
                        oCreditNote.Lines.Rate = Convert.ToDouble(tpFundTransac.TransRate.HasValue && tpFundTransac.TransRate.Value != 0 ? tpFundTransac.TransRate.Value : 1); // No debe ser cero//TaxCode = "IGV_EXE";
                        oCreditNote.Lines.TaxCode = company.DefTaxCode/*"NA"*/;
                        oCreditNote.Lines.PriceAfterVAT = Convert.ToDouble(company.MainCurrency == tpFundTransac.TransCurr ? tpFundTransac.TransAmnt : tpFundTransac.FCTransAmnt);
                        oCreditNote.Lines.LineTotal = Convert.ToDouble(company.MainCurrency == tpFundTransac.TransCurr ? tpFundTransac.TransAmnt : tpFundTransac.FCTransAmnt);
                        oCreditNote.Lines.RowTotalFC = Convert.ToDouble(tpFundTransac.FCTransAmnt);
                        oCreditNote.Lines.UnitPrice = Convert.ToDouble(company.MainCurrency == tpFundTransac.TransCurr ? tpFundTransac.TransAmnt : tpFundTransac.FCTransAmnt);
                        //oCreditNote.Lines.OpenAmount = LCTransAmnt;
                        //oCreditNote.Lines.OpenAmountFC = tpFundTransac.FCTransAmnt;
                        oCreditNote.Lines.GrossPrice = Convert.ToDouble(company.MainCurrency == tpFundTransac.TransCurr ? tpFundTransac.TransAmnt : tpFundTransac.FCTransAmnt);
                        oCreditNote.Lines.GrossTotal = Convert.ToDouble(LCTransAmnt);
                        oCreditNote.Lines.GrossTotalFC = Convert.ToDouble(tpFundTransac.FCTransAmnt);
                        oCreditNote.Lines.AccountCode = policy.BridgeAccount;
                        oCreditNote.Lines.ItemDescription = "DEVOLUCIÓN DE FONDO TIPO " + Enum.GetName(typeof(TpFundTypeEnums), tpFund.TpFundType).Replace("_", " ").ToUpper();

                        //var temp = oCreditNote.GetAsXML(); // Testing
                        if (oCreditNote.Add() != 0)
                        {
                            cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                            errorMessage = $"DI API ERROR (oCreditNote) :: Fondo N° {tpFund.TpFundCode} :: [{errorCode}] {errorMessage}";

                            activity = new ServiceActivity()
                            {
                                IdCompany = company.Id,
                                ActivityType = (int)ActivityTypeEnum.Error,
                                ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo_de_tercero,
                                ObjectSubType = tpFundTransac.TransSubType,
                                ObjectID = tpFundTransac.Id,
                                ActivityCode = errorCode.ToString(),
                                ActivityMessage = errorMessage
                            };

                            throw new System.Exception(errorMessage);
                        }
                        else
                        {
                            var docEntry = cnn.oCompany.GetNewObjectKey();

                            tpFundTransac.IdUpdUser = 0;
                            tpFundTransac.IsIntegrated = true;
                            tpFundTransac.IntegrationDate = DateTime.Now;
                            tpFundTransac.IntegrationCode = docEntry;
                            tpFundTransac.IntegrationType = (int)FundTransIntegrationTypeEnum.Nota_de_crédito_de_clientes;

                            var tpFundTransacDet = new TpFundTransDet()
                            {
                                IdTpFundTransac = tpFundTransac.Id,
                                IntegrationDate = DateTime.Now,
                                IntegrationCode = docEntry,
                                IntegrationType = (int)FundTransDetIntegrationTypeEnum.Nota_de_crédito_de_clientes,
                                IdExpense = null,
                                IdExpReport = null,
                                CreatedAt = DateTime.Now,
                                IdCreaUser = 0,
                                IsDeleted = false
                            };

                            TpFundTransacDAO.CreateTpFundTransDet(tpFundTransacDet);
                        }

                        TpFundTransacDAO.UpdateTpFundTransac(tpFundTransac);
                    }
                }
                else
                {
                    // TODO: Pago efectuado (no es un "pago a cuenta" debido a que es una devolución- Se debe enlazar al pago recibido) 


                }

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
            }
            catch (Exception ex)
            {
                var msg = $"[MigrarTpFundTransacs] Transacción N° { tpFundTransac.Id } no procesada :: {ex.Message}";

                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo_de_tercero,
                        ObjectSubType = tpFundTransac.TransSubType,
                        ObjectID = tpFundTransac.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                
                log.Info(msg);
            }
            finally
            {
                if (activity != null) ActivityDAO.CreateActivity(activity);
                cnn.ReleaseComObject(oCreditNote);
                oCreditNote = null;
            }
        }

        private void Abono(DIAPIConnection cnn, Company company, TpFundTransac tpFundTransac)
        {
            throw new NotImplementedException();
        }

        private void CargoPorRendicion(DIAPIConnection cnn, Company company, TpFundTransac tpFundTransac)
        {
            bool IsCustomerFC = false;

            TpFund tpFund; BPartner bPClient; Expense expense; Policy policy;
            TpFundTransDet tpFundTransDet;
            ServiceActivity activity = null;
            SAPbobsCOM.JournalEntries oJournalEntry = null;
            try
            {
                tpFund = TpFundDAO.GetTpFundById(tpFundTransac.IdTpFund);
                bPClient = tpFund.BPartner ?? BPartnerDAO.GetBPartnerById(tpFund.IdBPartner);
                expense = ExpenseDAO.GetExpenseById(tpFundTransac.IdExpense.Value);
                policy = expense.Policy ?? PolicyDAO.GetPolicyById(expense.IdPolicy);

                IsCustomerFC = tpFund.FundCurr != company.MainCurrency;

                cnn.oCompany.StartTransaction();

                oJournalEntry = (SAPbobsCOM.JournalEntries)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
                oJournalEntry.Reference = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum).GetStringBySize(100);
                oJournalEntry.Indicator = expense.DocType;
                oJournalEntry.DueDate = tpFundTransac.TransDate;
                oJournalEntry.ReferenceDate = tpFundTransac.TransDate;
                oJournalEntry.TaxDate = tpFundTransac.TransDate;
                oJournalEntry.VatDate = tpFundTransac.TransDate;
                oJournalEntry.Memo = tpFundTransac.Comment.GetStringBySize(50);

                //Campos de usuario (cabecera): 
                oJournalEntry.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                oJournalEntry.UserFields.Fields.Item("U_SCR_TOS").Value = "10";
                oJournalEntry.UserFields.Fields.Item("U_SCR_COS").Value = expense.Id.ToString();
                oJournalEntry.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";

                oJournalEntry.Lines.AccountCode = tpFund.AccountCode;
                oJournalEntry.Lines.ShortName = bPClient.CardCode;
                oJournalEntry.Lines.FCCurrency = (IsCustomerFC ? tpFund.FundCurr : null);
                oJournalEntry.Lines.Debit = Convert.ToDouble(tpFundTransac.TransAmnt);
                oJournalEntry.Lines.FCDebit = Convert.ToDouble(IsCustomerFC ? tpFundTransac.FCTransAmnt : 0);
                oJournalEntry.Lines.Credit = 0;
                oJournalEntry.Lines.FCCredit = 0;
                oJournalEntry.Lines.TaxDate = tpFundTransac.TransDate;
                oJournalEntry.Lines.DueDate = tpFundTransac.TransDate;
                oJournalEntry.Lines.VatDate = tpFundTransac.TransDate;

                //Campos de usuario: 
                oJournalEntry.Lines.UserFields.Fields.Item("U_SCR_ADJ").Value = GetExpenseFileRute(company.Id, expense.Id);  // RUTA DEL ARCHIVO ADJUNTO                            

                if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                {
                    ExpReport expReport = ExpReportDAO.GetExpReportById(expense.IdExpReport.Value);
                    Fund fund = expReport.IdFund.HasValue ? FundDAO.GetFundById(expReport.IdFund.Value) : null;
                    FundRequest fundReq = null;
                    if (fund != null && fund.IdFundRequest.HasValue)
                    {
                        fundReq = FundReqDAO.GetFundRequestById(fund.IdFundRequest.Value);
                    }
                    var expUser = UserDAO.GetUserById(expense.IdCreaUser);
                    var expTraces = ExpTraceDAO.GetExpTraceByIdExp(expense.Id);
                    if (expTraces != null && expTraces.Count == 0) expTraces = null;
                    var expTrace = expTraces == null ? null : (from et in expTraces where et.IdUser != expUser.Id orderby et.Id descending select et).FirstOrDefault();
                    var appUser = expTrace == null ? null : UserDAO.GetUserById(expTrace.IdUser);


                    /// Llenado de campos de usuario de REM según el orden en que aparecen.
                    /// Actualizado el 13/07/2020
                    oJournalEntry.Lines.Reference1 = string.Join("-", expense.DocType == "DI" ? (expense.StrUsFldVls_1 ?? "") : expense.DocType, expense.FolioPref, expense.FolioNum);
                    oJournalEntry.Lines.Reference2 = expense.BPartner != null ? expense.BPartner.CardName.GetStringBySize(100) : "";
                    oJournalEntry.Lines.AdditionalReference = expense.BPartner != null ? expense.BPartner.CardCode.GetStringBySize(27) : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_CDSN").Value = bPClient != null ? bPClient.CardCode : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NMSN").Value = bPClient != null ? bPClient.CardName : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_TPGT").Value = "GC";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_PRFD").Value = "Y";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROPF").Value = tpFund.TpFundCode;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROSF").Value = fundReq != null ? fundReq.Code : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ABOR").Value = tpFund.EmployName;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROS").Value = string.Join(tpFund.OrderCode, "-", tpFund.OrderName);
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_MNPF").Value = tpFund.FundCurr;
                    if (!string.IsNullOrEmpty(expense.StrUsFldVls_2)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_COCE").Value = expense.StrUsFldVls_2;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_DESCR").Value = expense.Comments.GetStringBySize(50);
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_SLPU").Value = expUser != null ? expUser.AliasName : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_APPU").Value = appUser != null ? appUser.AliasName : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    if (!string.IsNullOrEmpty(expense.StrUsFldVls_1)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_TDGE").Value = expense.StrUsFldVls_1;

                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ESTREG").Value = "N";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_GSCL").Value = "FCLI";

                    ///Fin de la actualización
                }

                oJournalEntry.Lines.Add();

                oJournalEntry.Lines.AccountCode = policy.BridgeAccount ?? company.DefTempAccount;
                oJournalEntry.Lines.FCCurrency = (IsCustomerFC ? tpFund.FundCurr : null);
                oJournalEntry.Lines.Debit = 0;
                oJournalEntry.Lines.FCDebit = 0;
                oJournalEntry.Lines.Credit = Convert.ToDouble(tpFundTransac.TransAmnt);
                oJournalEntry.Lines.FCCredit = Convert.ToDouble(IsCustomerFC ? tpFundTransac.FCTransAmnt : 0);
                oJournalEntry.Lines.TaxDate = tpFundTransac.TransDate;
                oJournalEntry.Lines.DueDate = tpFundTransac.TransDate;
                oJournalEntry.Lines.VatDate = tpFundTransac.TransDate;

                oJournalEntry.Lines.Add();

                if (oJournalEntry.Add() != 0)
                {
                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                    errorMessage = $"DI API ERROR (oJournalEntry) :: Fondo N° {tpFund.TpFundCode} :: [{errorCode}] {errorMessage}";

                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo_de_tercero,
                        ObjectSubType = tpFundTransac.TransSubType,
                        ObjectID = tpFundTransac.Id,
                        ActivityCode = errorCode.ToString(),
                        ActivityMessage = errorMessage
                    };

                    throw new System.Exception(errorMessage);
                }

                string newTransId = cnn.oCompany.GetNewObjectKey();

                //Este asiento representa al gasto. Se creó aquí porque es una operación con fondo de cliente.
                expense.IdUpdUser = 0;
                expense.IsIntegrated = true;
                expense.IntegrationDate = DateTime.Now;
                expense.IntegrationCode = newTransId;
                expense.IntegrationType = (int)ExpenseIntegrationTypeEnum.Registro_en_el_diario;

                ExpenseDAO.UpdateExpense(expense);

                tpFundTransac.IdUpdUser = 0;
                tpFundTransac.IsIntegrated = true;
                tpFundTransac.IntegrationDate = DateTime.Today;
                tpFundTransac.IntegrationCode = newTransId;
                tpFundTransac.IntegrationType = (int)ExpenseIntegrationTypeEnum.Registro_en_el_diario;

                tpFundTransDet = new TpFundTransDet()
                {
                    IdTpFundTransac = tpFundTransac.Id,
                    IntegrationDate = tpFundTransac.IntegrationDate ?? DateTime.Now,
                    IntegrationCode = tpFundTransac.IntegrationCode,
                    IntegrationType = tpFundTransac.IntegrationType ?? (int)TpFundTransDetIntegrationTypeEnum.Registro_en_el_diario,
                    IdExpense = tpFundTransac.IdExpense,
                    IdExpReport = null,
                    CreatedAt = tpFundTransac.CreatedAt,
                    IdCreaUser = 0,
                    IsDeleted = false
                };

                TpFundTransacDAO.CreateTpFundTransDet(tpFundTransDet);

                TpFundTransacDAO.UpdateTpFundTransac(tpFundTransac);

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
            }
            catch (WebException we)
            {
                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                var msg = $"[MigrarTpFundTransac] Transacción N° { tpFundTransac.Id } no procesada :: ";

                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                SvrException error = new JavaScriptSerializer().Deserialize<SvrException>(reader.ReadToEnd());

                if (error != null)
                {
                    msg += $"[ { error.Capa }.Exception] { error.Descripcion }.";
                }
                else
                {
                    msg += "Error desconocido mientras se migraban los objetos a SICER.";
                }

                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo_de_tercero,
                        ObjectSubType = tpFundTransac.TransSubType,
                        ObjectID = tpFundTransac.Id,
                        ActivityCode = httpStCode.ToString(),
                        ActivityMessage = msg
                    };
                }

                
                log.Info(msg);
            }
            catch (Exception ex)
            {
                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                var msg = $"[MigrarTpFundTransac] Transacción N° { tpFundTransac.Id } no procesada :: { ex.Message } ";

                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo_de_tercero,
                        ObjectSubType = tpFundTransac.TransSubType,
                        ObjectID = tpFundTransac.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }              

                
                log.Info(msg);
            }
            finally
            {
                if (activity != null) ActivityDAO.CreateActivity(activity);
                cnn.ReleaseComObject(oJournalEntry);
                oJournalEntry = null;
            }
        }

        private string GetExpenseFileRute(int idCompany = 0, int idExpense = 0, int idExpenseReport = 0)
        {
            var list = FileDAO.GetFiles(
                            (idCompany <= 0) ? string.Empty : idCompany.ToString(),
                            (idExpense <= 0) ? string.Empty : idExpense.ToString(),
                            (idExpenseReport <= 0) ? string.Empty : idExpenseReport.ToString()
                            );

            if (list != null)
            {
                StringBuilder stringBuilder = new StringBuilder();
                foreach (var item in list)
                {
                    stringBuilder.AppendFormat("{0}|", item.FilePath);
                }

                return stringBuilder.ToString();
            }
            else
            {
                return "";
            }

        }

        internal class SvrException
        {
            public string Capa { get; set; }
            public string Codigo { get; set; }
            public string Descripcion { get; set; }
        }
    }

}
