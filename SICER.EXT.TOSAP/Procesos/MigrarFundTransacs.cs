using Newtonsoft.Json;
using SICER.EXT.TOSAP.Herramientas;
using SICER.EXT.TOSAP.Libreria.Dao;
using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.Enums.Domains;
using SICER.EXT.TOSAP.Libreria.Enums.Others;
using SICER.EXT.TOSAP.Libreria.Extensions;
using SICER.EXT.TOSAP.Libreria.Helpers;
using SICER.EXT.TOSAP.Libreria.Models;
using SICER.EXT.TOSAP.Libreria.SAP.DIAPI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;

namespace SICER.EXT.TOSAP.Procesos
{
    /// <summary>
    /// Crea las transacciones registradas en SICER en SAP según corresponda a su tipo.
    /// </summary>
    class MigrarFundTransacs : Useful
    {
        private string msg;

        public MigrarFundTransacs()
        {
            string methodName = "MigrarFundTransacs/MigrarFundTransacs";
            List<FundTransac> fundTransacs;
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    fundTransacs = FundTransacDAO.GetPendentsFundTransactions(company.Id);
                    if (fundTransacs == null || fundTransacs.Count <= 0) continue;

                    using (var cnn = new DIAPIConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw,
                        company.SAPuserDB, company.SAPpassDB, company.DBType, company.SAPdbServer, company.SAPLicenseServer))
                    {
                        ProcessFundTransacInSAP(cnn, company, fundTransacs);
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
        }

        private void ProcessFundTransacInSAP(DIAPIConnection cnn, Company company, List<FundTransac> fundTransacs)
        {
            string methodName = "MigrarFundTransacs/ProcessFundTransacInSAP";
            FundTransac fundTransac;
            ServiceActivity activity = null;

            foreach (var ft in fundTransacs)
            {
                msg = string.Empty;
                fundTransac = ft;
                try
                {
                    switch ((FundTransSubTypeEnum)fundTransac.TransSubType)
                    {
                        case FundTransSubTypeEnum.Apertura:
                        case FundTransSubTypeEnum.Abono_automático:
                            if (fundTransac.TransType == (int)FundTransTypeEnum.Abono)
                            {
                                Abono(cnn, company, ref fundTransac);
                            }
                            break;
                        case FundTransSubTypeEnum.Clausura:
                        case FundTransSubTypeEnum.Devolución:
                            if (fundTransac.TransType == (int)FundTransTypeEnum.Cargo)
                            {
                                DevoluciónDeFondo(cnn, company, ref fundTransac);
                            }
                            break;
                        case FundTransSubTypeEnum.Rendición:
                            if (fundTransac.TransType == (int)FundTransTypeEnum.Cargo)
                            {
                                CargoPorRendicion(cnn, company, ref fundTransac);
                            }
                            else if (fundTransac.TransType == (int)FundTransTypeEnum.Abono)
                            {
                                Abono(cnn, company, ref fundTransac);
                            }
                            break;
                        case FundTransSubTypeEnum.Ninguno:
                            if (fundTransac.TransType == (int)FundTransTypeEnum.Abono)
                            {
                                Abono(cnn, company, ref fundTransac);
                            }
                            else
                            {
                                DevoluciónDeFondo(cnn, company, ref fundTransac);
                            }
                            break;
                        default:
                            throw new Exception(string.Format("El TransSubType con código {0} no ha sido implementado.", fundTransac.TransSubType));
                    }
                }
                catch (Exception ex)
                {
                    if (activity == null)
                    {
                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Advertencia,
                            ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                            ObjectSubType = fundTransac.TransSubType,
                            ObjectID = fundTransac.Id,
                            ActivityCode = "-9999",
                            ActivityMessage = ex.Message
                        };
                    }

                    Console.WriteLine(ex.Message);
                    Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                }
                finally
                {
                    if (activity != null)
                    {
                        ActivityDAO.CreateActivity(activity);
                        activity = null;
                    }
                }
            }
        }

        private void DevoluciónDeFondo(DIAPIConnection cnn, Company company, ref FundTransac fundTransac)
        {
            string methodName = "MigrarFundTransacs/DevoluciónDeFondo";
            SAPbobsCOM.Payments oIncomingPayment = null;
            User user;
            Fund fund;
            decimal dTotalSum;
            decimal dTotalSumMN = 0;
            ServiceActivity activity = null;
            FundTransacDet fundTransacDet = null;
            bool bChangeDocDate;
            try
            {
                fund = FundDAO.GetFundById(fundTransac.IdFund);
                user = UserDAO.GetUserById(fund.IdOwnUser);

                if (fund.FundCurr == company.MainCurrency)
                {
                    dTotalSum = dTotalSumMN = fundTransac.TransAmnt;
                }
                else
                {
                    //dTotalSum = fundTransac.FCTransAmnt;
                    dTotalSum = fundTransac.FCTransAmnt;

                    if (fundTransac.TransAmnt == 0 && fundTransac.TransCurr == fund.FundCurr)
                    {
                        dTotalSumMN = ConvertToLocalCurr(fundTransac.FCTransAmnt, fundTransac.TransRate, company.NumberDecimal);
                    }
                    else
                    {
                        dTotalSumMN = fundTransac.TransAmnt;
                    }
                }

                bChangeDocDate = ChangeDateOfDocument(cnn, company, fundTransac.TransDate);

                if (bChangeDocDate)
                {
                    throw new System.Exception($"Período Contable ({fundTransac.TransDate.ToString("MMMM")}) cerrado, actualice las fechas de contabilización de los gastos a migrar al SAP.");
                }

                if (!cnn.oCompany.InTransaction)
                    cnn.oCompany.StartTransaction();

                oIncomingPayment = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oIncomingPayments);

                oIncomingPayment.DocDate = bChangeDocDate ? DateTime.Today : fundTransac.TransAccDate; // Fecha de Contabilización
                oIncomingPayment.DueDate = bChangeDocDate ? DateTime.Today : fundTransac.TransAccDate; // Fecha de Vencimiento
                oIncomingPayment.TaxDate = fundTransac.TransDate; // Fecha del Documento
                oIncomingPayment.DocCurrency = fund.FundCurr; //fundTransac.TransCurr; //--> Ambos deberían ser lo mismo en teoría
                oIncomingPayment.DocRate = Convert.ToDouble(fund.FundCurr == company.MainCurrency ? 0 : (fundTransac.TransRate ?? 0));
                oIncomingPayment.Remarks = fundTransac.Comment;
                oIncomingPayment.JournalRemarks = fundTransac.Comment.GetStringBySize(50);
                //oIncomingPayment.JournalRemarks = fundTransac.Comment.GetStringBySize(50); //Revisar - acorta los comentarios

                #region Campos de usuario
                oIncomingPayment.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                oIncomingPayment.UserFields.Fields.Item("U_SCR_TOS").Value = "13"; //Devolución de fondo
                oIncomingPayment.UserFields.Fields.Item("U_SCR_COS").Value = fund.FundCode ?? fund.Id.ToString();
                oIncomingPayment.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                #endregion
                #region Campos de usuario - Localización
                // Mejora Nº31 Nº32 - Se necesita que la propiedad IsMSSLocalization este en TRUE para enviar los campos para Tipo de Medio de Pago 
                if (company.IsMSSLocalization)
                {
                    switch ((FundTransPaymentMethodEnum)fundTransac.PaymentMethod)
                    {
                        case FundTransPaymentMethodEnum.Ninguno:
                        case FundTransPaymentMethodEnum.Efectivo:
                            oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                            break;
                        case FundTransPaymentMethodEnum.Transferencia:
                            oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "003";
                            break;
                        case FundTransPaymentMethodEnum.Deposito:
                            // Mejora Nº32 Para Devoluciones se debe marcar el Tipo de Medio de Pago como 001 Deposito en Cuenta
                            oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "001";
                            break;
                    }
                }
                #endregion

                switch ((FundTransPaymentMethodEnum)fundTransac.PaymentMethod)
                {
                    case FundTransPaymentMethodEnum.Transferencia:
                        oIncomingPayment.TransferAccount = fundTransac.AccountCode;
                        oIncomingPayment.TransferSum = Convert.ToDouble(dTotalSum);
                        oIncomingPayment.TransferDate = fundTransac.TransDate;
                        oIncomingPayment.TransferReference = fundTransac.OperationCode; //El docEntry de la factura de proveedor
                        if (fundTransac.TransRate.HasValue && fundTransac.TransRate.Value != 0) oIncomingPayment.DocRate = Convert.ToDouble(fundTransac.TransRate.Value);
                        break;
                    case FundTransPaymentMethodEnum.Efectivo:
                    case FundTransPaymentMethodEnum.Ninguno:
                    default:
                        oIncomingPayment.CashAccount = fundTransac.AccountCode;
                        oIncomingPayment.CashSum = Convert.ToDouble(dTotalSum);
                        break;
                }

                if (fund.FundType == (int)FundTypeEnum.Caja_chica)
                {
                    oIncomingPayment.CardCode = fund.AccountCode;
                    oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rAccount;

                    oIncomingPayment.AccountPayments.AccountCode = fund.AccountCode;
                    oIncomingPayment.AccountPayments.SumPaid = Convert.ToDouble(dTotalSum);
                }
                else
                {
                    oIncomingPayment.CardCode = user.EmployCod;
                    oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;

                    oIncomingPayment.Invoices.DocEntry = GetOpeningDocumentDocEntry(cnn, company, fund, user.EmployCod, out SAPbobsCOM.BoRcptInvTypes invoiceType, out int docLine, out _, out _);
                    oIncomingPayment.Invoices.InvoiceType = invoiceType;
                    oIncomingPayment.Invoices.DocLine = docLine; //1;
                    oIncomingPayment.Invoices.DiscountPercent = 0;
                    oIncomingPayment.Invoices.SumApplied = Convert.ToDouble(dTotalSumMN);
                    oIncomingPayment.Invoices.AppliedFC = Convert.ToDouble(fundTransac.FCTransAmnt);
                }

                //var asXML = oIncomingPayment.GetAsXML();

                if (oIncomingPayment.Add() != 0)
                {
                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                    errorMessage = $"DI API ERROR (oIncomingPayment) :: Fondo N° {fund.FundCode} :: [{errorCode}] {errorMessage}";

                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        ActivityCode = errorCode.ToString(),
                        ActivityMessage = errorMessage
                    };

                    throw new System.Exception(errorMessage);
                }
                else
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Éxito,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        IsHidden = true,
                        ActivityCode = "0",
                        ActivityMessage = "Se ha procesado el cargo en SAP exitosamente."
                    };

                    var docEntry = cnn.oCompany.GetNewObjectKey();
                    UpdateFundTransac(success: true, ref fundTransac, ref fundTransacDet, company.ActPaymntAssess, (int)FundTransIntegrationTypeEnum.Pago_recibido, docEntry);
                }

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
            }
            catch (Exception ex)
            {
                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                msg = ($"[MigrarFundTransacs] Transacción N° {fundTransac.Id} no procesada :: {ex.Message}");
                if (activity == null || (activity != null && activity.ActivityType != (int)ActivityTypeEnum.Error))
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }

                UpdateFundTransac(success: false, ref fundTransac, ref fundTransacDet, ActPaymntAssess: company.ActPaymntAssess);

                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                if (activity != null) ActivityDAO.CreateActivity(activity);
                cnn.ReleaseComObject(oIncomingPayment);
                oIncomingPayment = null;
            }
        }

        private bool ChangeDateOfDocument(DIAPIConnection cnn, Company company, DateTime date)
        {
            SAPbobsCOM.Recordset oRecordset = null;
            bool changeDate = false;
            try
            {
                oRecordset = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRecordset.DoQuery(Queries.GetPeriodStatQuery(cnn.oCompany.DbServerType, date));

                if (oRecordset.RecordCount > 0)
                {
                    var state = oRecordset.Fields.Item("PeriodStat").Value.ToString();

                    // N: Unlocked, S: Unlocked Except Sales, C: Closing Period, Y: Locked, A: Archived
                    if (state == "N" || state == "C")
                    {
                        changeDate = false;
                    }
                    else
                    {
                        changeDate = true;
                    }

                    //changeDate = oRecordset.Fields.Item("PeriodStat").Value.ToString() != "N"; // N: Unlocked, S: Unlocked Except Sales, C: Closing Period, Y: Locked, A: Archived
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                cnn.ReleaseComObject(oRecordset);
                oRecordset = null;
            }
            return changeDate;
        }

        private void CargoPorRendicion(DIAPIConnection cnn, Company company, ref FundTransac fundTransac)
        {
            string methodName = "MigrarFundTransacs/CargoPorRendicion";
            bool IsExpenseFC, IsFundFC;
            double dExchRate = 0;
            Expense expense; ExpReport expReport;
            User requestUser; Policy policy; Fund fund;
            ServiceActivity activity = null;
            try
            {
                if (!fundTransac.IdExpense.HasValue || fundTransac.IdExpense.Value == 0)
                {
                    throw new System.Exception("La transacción no tiene el IdExpense válido.");
                }

                expense = ExpenseDAO.GetExpenseById(fundTransac.IdExpense.Value, true);

                expReport = ExpReportDAO.GetExpReportById(expense.IdExpReport.Value);
                requestUser = UserDAO.GetUserById(expReport != null ? expReport.IdRequestUser : expense.IdCreaUser);
                policy = expense.Policy ?? PolicyDAO.GetPolicyById(expense.IdPolicy);
                fund = FundDAO.GetFundById(fundTransac.IdFund);

                IsFundFC = (fund.FundCurr != company.MainCurrency);
                IsExpenseFC = (expense.Currency != company.MainCurrency);

                if (IsExpenseFC)
                {
                    dExchRate = Convert.ToDouble(expense.ExchRateSC);
                }

                if (IsFundFC && dExchRate == 0)
                {
                    dExchRate = Convert.ToDouble(GetCurrencyRate(cnn, fund.FundCurr, expense.DocDate));
                }

                int iTimes = 2;
                switch ((ExpenseDocSubTypeEnum)expense.DocSubType)
                {
                    case ExpenseDocSubTypeEnum.Registro_de_compras:
                        CargoPorRendicionDocSubType1(cnn,
                            company,
                            fundTransac,
                            IsExpenseFC,
                            IsFundFC,
                            dExchRate,
                            expense,
                            expReport,
                            requestUser,
                            policy,
                            fund,
                            iTimes); break;
                    case ExpenseDocSubTypeEnum.Gasto_directo:
                        CargoPorRendicionDocSubType2(cnn,
                            company,
                            fundTransac,
                            IsFundFC,
                            dExchRate,
                            expense,
                            expReport,
                            requestUser,
                            policy,
                            fund,
                            iTimes); break;
                    case ExpenseDocSubTypeEnum.Reembolso_a_cliente:
                        CargoPorRendicionDocSubType3(
                            cnn,
                            company,
                            fundTransac,
                            IsFundFC,
                            dExchRate,
                            expense,
                            expReport,
                            requestUser,
                            policy,
                            fund,
                            iTimes); break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                msg = ("[MigrarFundTransacs] Transacción N° " + fundTransac.Id + " no procesada :: " + ex.Message);

                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }

                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                if (activity != null) ActivityDAO.CreateActivity(activity);
            }
        }

        private void CargoPorRendicionDocSubType1(DIAPIConnection cnn,
                                                  Company company,
                                                  FundTransac fundTransac,
                                                  bool IsExpenseFC,
                                                  bool IsFundFC,
                                                  double dExchRate,
                                                  Expense expense,
                                                  ExpReport expReport,
                                                  User requestUser,
                                                  Policy policy,
                                                  Fund fund,
                                                  int iTimes, // Debido a que este método es llamado recursivamente, se necesita poder detener este proceso en caso caiga en un bucle.
                                                  bool PayNoDoc = false)// Es pago a cuenta            
        {
            string methodName = "MigrarFundTransacs/CargoPorRendicionDocSubType1";
            FundTransacDet fundTransacDet;
            List<FundTransacDet> fundTransacDetToCreate = new List<FundTransacDet>();
            List<FundTransacDet> fundTransacDets = new List<FundTransacDet>();
            ServiceActivity activity = null;

            SAPbobsCOM.Payments oIncomingPayment = null;
            SAPbobsCOM.Payments oVendorPayments = null;
            SAPbobsCOM.Documents oPurchaseInvoice = null;

            string vpDocEntry;
            string ipDocEntry;

            try
            {
                //Se ha cambiado expense.CreateAt a expense.DocDate para que los pagos de los gastos mantengan la fecha de contabilización definida en los documentos de gastos
                DateTime dateToCheck = expense.DocAccDate.HasValue ? expense.DocAccDate.Value : expReport.CloseDate.Value;
                bool bChangeDocDate = ChangeDateOfDocument(cnn, company, dateToCheck);

                if (bChangeDocDate)
                {
                    throw new System.Exception($"Período Contable ({dateToCheck.ToString("MMMM")}) cerrado, actualice las fechas de contabilización de los gastos a migrar al SAP.");
                }

                if (cnn.oCompany.InTransaction == false)
                    cnn.oCompany.StartTransaction();

                iTimes--;
                #region Registro_de_compras

                if (string.IsNullOrEmpty(expense.IntegrationCode))
                {
                    throw new System.Exception("El gasto no tiene el código de integración esperado.");
                }

                oPurchaseInvoice = (SAPbobsCOM.Documents)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseInvoices);
                if (oPurchaseInvoice.GetByKey(int.Parse(expense.IntegrationCode)))
                {
                    oVendorPayments = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);

                    oVendorPayments.CardCode = oPurchaseInvoice.CardCode;
                    oVendorPayments.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;

                    oVendorPayments.DocDate = expense.DocAccDate.Value;
                    oVendorPayments.DueDate = expense.DocAccDate.Value;

                    //if (!string.IsNullOrEmpty(expense.RetCode) && (expense.RetAmount + expense.RetAmountFC) > 0)
                    //{
                    //    oVendorPayments.DocDate = DateTime.Today;
                    //    oVendorPayments.DueDate = DateTime.Today;
                    //}
                    //else
                    //{
                    //    oVendorPayments.DocDate = bChangeDocDate ? DateTime.Today : oPurchaseInvoice.DocDate;
                    //    oVendorPayments.DueDate = bChangeDocDate ? DateTime.Today : oPurchaseInvoice.DocDueDate;
                    //}

                    oVendorPayments.TaxDate = oPurchaseInvoice.TaxDate;
                    oVendorPayments.DocCurrency = expense.Currency;
                    oVendorPayments.DocRate = IsExpenseFC ? dExchRate : 0;
                    oVendorPayments.CashAccount = policy.BridgeAccount ?? company.DefTempAccount;
                    oVendorPayments.CashSum = Convert.ToDouble(IsExpenseFC ? expense.AppliedFC : expense.AppliedSC);
                    oVendorPayments.Remarks = oPurchaseInvoice.Comments;
                    oVendorPayments.JournalRemarks = oPurchaseInvoice.JournalMemo;

                    #region Campos de usuario - SICER
                    oVendorPayments.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = "12"; // Cargo por rendición
                    oVendorPayments.UserFields.Fields.Item("U_SCR_COS").Value = fund.FundCode ?? fund.Id.ToString();
                    oVendorPayments.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                    #endregion

                    #region Campos de usuario - Localización
                    //if (company.IsMSSLocalization)
                    //{
                    //    oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                    //}
                    oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "003";
                    #endregion

                    oVendorPayments.Invoices.DocEntry = oPurchaseInvoice.DocEntry;
                    oVendorPayments.Invoices.InvoiceType = SAPbobsCOM.BoRcptInvTypes.it_PurchaseInvoice;
                    oVendorPayments.Invoices.DiscountPercent = 0;
                    oVendorPayments.Invoices.SumApplied = Convert.ToDouble(expense.AppliedSC);
                    oVendorPayments.Invoices.AppliedFC = Convert.ToDouble(fundTransac.FCTransAmnt);

                    var result = oVendorPayments.GetAsXML();

                    if (oVendorPayments.Add() != 0)
                    {
                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                        errorMessage = $"DI API ERROR (oVendorPayments) :: Fondo N° {fund.FundCode} :: [{errorCode}] {errorMessage}";
                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                            ObjectSubType = fundTransac.TransSubType,
                            ObjectID = fundTransac.Id,
                            ActivityCode = errorCode.ToString(),
                            ActivityMessage = errorMessage
                        };

                        throw new System.Exception(errorMessage);
                    }
                    else
                    {
                        var docEntry = cnn.oCompany.GetNewObjectKey();

                        vpDocEntry = docEntry;
                        expense.PaymentDocEntry = docEntry;

                        fundTransac.IsIntegrated = true;
                        fundTransac.IntegrationType = (int)FundTransIntegrationTypeEnum.Pago_efectuado;
                        fundTransac.IntegrationDate = DateTime.Now;
                        fundTransac.IntegrationCode = docEntry;
                        fundTransac.OperationCode = docEntry;
                        fundTransac.IdUpdUser = 0;

                        //Mejora 22 - Añadir estado StatusSAP al abono relacionado al Fondo
                        fundTransac.StatusSAP = 1; // 1: Migrado 2: Con Error

                        fundTransacDet = new FundTransacDet()
                        {
                            IdFundTransac = fundTransac.Id,
                            IntegrationDate = DateTime.Now,
                            IntegrationCode = docEntry,
                            IntegrationType = (int)FundTransDetIntegrationTypeEnum.Pago_efectuado,
                            IdExpense = expense.Id,
                            IdExpReport = expReport.Id,
                            CreatedAt = DateTime.Now,
                            IdCreaUser = 0,
                            IsDeleted = false
                        };

                        fundTransacDetToCreate.Add(fundTransacDet);
                    }

                    oIncomingPayment = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oIncomingPayments);

                    //Revisar caso
                    oIncomingPayment.DocDate = fundTransac.TransAccDate; //fecha de contabilización
                    //oIncomingPayment.DocDate = DateTime.Today;
                    oIncomingPayment.DueDate = fundTransac.TransAccDate; //fecha de vencimiento
                    //oIncomingPayment.DueDate = DateTime.Today;
                    oIncomingPayment.TaxDate = fundTransac.TransDate; //fecha del documento
                    //oIncomingPayment.TaxDate = DateTime.Today;
                    oIncomingPayment.CashAccount = policy.BridgeAccount ?? company.DefTempAccount;
                    oIncomingPayment.CashSum = Convert.ToDouble(IsFundFC ? expense.AppliedFC : expense.AppliedSC);
                    oIncomingPayment.DocCurrency = fund.FundCurr;
                    oIncomingPayment.DocRate = IsFundFC ? dExchRate : 0;
                    oIncomingPayment.Remarks = oPurchaseInvoice.Comments;
                    oIncomingPayment.JournalRemarks = oPurchaseInvoice.JournalMemo;

                    #region Campos de usuario
                    oIncomingPayment.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_TOS").Value = "12";
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_COS").Value = fund.FundCode ?? fund.Id.ToString();
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                    #endregion
                    #region Campos de usuario - Localización
                    //if (company.IsMSSLocalization)
                    //{
                    //    oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                    //}
                    oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "003";
                    #endregion

                    if (fund.FundType == (int)FundTypeEnum.Caja_chica)
                    {
                        oIncomingPayment.CardCode = fund.AccountCode;
                        oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rAccount;

                        oIncomingPayment.AccountPayments.AccountCode = fund.AccountCode;
                        oIncomingPayment.AccountPayments.SumPaid = Convert.ToDouble(IsFundFC ? expense.AppliedFC : expense.AppliedSC);
                    }
                    else
                    {
                        var user = UserDAO.GetUserById(fund.IdOwnUser);

                        oIncomingPayment.CardCode = user.EmployCod;
                        oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;

                        if (PayNoDoc == false)
                        {
                            //var user = UserDAO.GetUserById(fund.IdOwnUser);

                            oIncomingPayment.Invoices.DocEntry = GetOpeningDocumentDocEntry(cnn, company, fund, user.EmployCod, out SAPbobsCOM.BoRcptInvTypes invoiceType, out int docLine, out decimal debit, out decimal FCDebit); //GetOpeningDocumentDocEntry(cnn, company, fund.Id, out SAPbobsCOM.BoRcptInvTypes invoiceType) /*oPurchaseInvoice.DocEntry*/;
                            oIncomingPayment.Invoices.InvoiceType = invoiceType;
                            oIncomingPayment.Invoices.DocLine = docLine;//1;
                            oIncomingPayment.Invoices.DiscountPercent = 0;

                            oIncomingPayment.Invoices.SumApplied = Convert.ToDouble(expense.AppliedSC);
                            oIncomingPayment.Invoices.AppliedFC = Convert.ToDouble(fundTransac.FCTransAmnt);
                        }

                        oIncomingPayment.ControlAccount = fund.AccountCode;
                    }

                    //var result1 = oIncomingPayment.GetAsXML();

                    if (oIncomingPayment.Add() != 0)
                    {
                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);

                        if (errorCode == -10 && iTimes > 0) // DI API ERROR (oIncomingPayment): [-10] Asiento no tiene saldo pendiente 
                        {
                            cnn.ReleaseComObject(oIncomingPayment);
                            oIncomingPayment = null;
                            cnn.ReleaseComObject(oVendorPayments);
                            oVendorPayments = null;
                            cnn.ReleaseComObject(oPurchaseInvoice);
                            oPurchaseInvoice = null;

                            CargoPorRendicionDocSubType1(cnn,
                            company,
                            fundTransac,
                            IsExpenseFC,
                            IsFundFC,
                            dExchRate,
                            expense,
                            expReport,
                            requestUser,
                            policy,
                            fund,
                            iTimes, true);

                            return;
                        }

                        errorMessage = "DI API ERROR (oIncomingPayment): [" + errorCode + "] " + errorMessage;
                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                            ObjectSubType = fundTransac.TransSubType,
                            ObjectID = fundTransac.Id,
                            ActivityCode = errorCode.ToString(),
                            ActivityMessage = errorMessage
                        };

                        throw new System.Exception(errorMessage);
                    }
                    else
                    {
                        var docEntry = cnn.oCompany.GetNewObjectKey();
                        ipDocEntry = docEntry;

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Éxito,
                            ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                            ObjectSubType = fundTransac.TransSubType,
                            ObjectID = fundTransac.Id,
                            ActivityCode = "0",
                            ActivityMessage = "Se ha cancelado el gasto en SAP con el saldo del fondo exitosamente.",
                            IsHidden = true
                        };

                        fundTransacDet = new FundTransacDet()
                        {
                            IdFundTransac = fundTransac.Id,
                            IntegrationDate = DateTime.Now,
                            IntegrationCode = cnn.oCompany.GetNewObjectKey(),
                            IntegrationType = (int)FundTransDetIntegrationTypeEnum.Pago_recibido,
                            IsPayNoDoc = PayNoDoc,
                            IdExpense = expense.Id,
                            IdExpReport = expReport.Id,
                            CreatedAt = DateTime.Now,
                            IdCreaUser = 0,
                            IsDeleted = false
                        };
                        fundTransacDetToCreate.Add(fundTransacDet);
                    }

                    foreach (var item in fundTransacDetToCreate)
                    {
                        fundTransacDets.Add(FundTransacDAO.CreateFundTransacDet(item));
                    }

                    FundTransacDAO.UpdateFundTransac(fundTransac);

                    var expens = JsonConvert.SerializeObject(expense);
                    ExpenseDAO.UpdateExpense2(expense);

                    if (cnn.oCompany.InTransaction)
                        cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                    //Mejora exclusiva para Galilea
                    UpdatingReferencesDocType1(cnn, company, int.Parse(vpDocEntry), int.Parse(ipDocEntry), ref activity);

                    ValidatePayNoDocPostTransaction(cnn, fundTransacDets);
                }

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                #endregion
            }
            catch (Exception ex)
            {
                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                msg = ("[MigrarFundTransacs] Transacción N° " + fundTransac.Id + " no procesada :: " + ex.Message);

                if (activity == null || activity.ActivityType == (int)ActivityTypeEnum.Éxito)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }

                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                if (activity != null) ActivityDAO.CreateActivity(activity);

                cnn.ReleaseComObject(oIncomingPayment);
                oIncomingPayment = null;
                cnn.ReleaseComObject(oVendorPayments);
                oVendorPayments = null;
                cnn.ReleaseComObject(oPurchaseInvoice);
                oPurchaseInvoice = null;
            }
        }

        private void UpdatingReferencesDocType1(DIAPIConnection cnn, Company company, int vpDocEntry, int ipDocEntry, ref ServiceActivity activity)
        {
            SAPbobsCOM.Recordset oRecordset = null;
            SAPbobsCOM.JournalEntries oJournalEntry = null;

            int vpTransId;
            int ipTransId;
            try
            {
                //Obtenemos el TransID del asiento generado por el pago efectuado
                oRecordset = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRecordset.DoQuery(Queries.GetOutgoingPaymentTransIdQuery(cnn.oCompany.DbServerType, vpDocEntry));
                if (oRecordset.RecordCount > 0)
                {
                    vpTransId = int.Parse(oRecordset.Fields.Item(0).Value.ToString());
                }
                else
                {
                    throw new Exception($"No se ha identificado el pago recibido relacionado a la rendición del gasto.");
                }

                //Obtenemos el asiento de diario generado por el pago recibido
                oRecordset.DoQuery(Queries.GetIncomingPaymentTransIdQuery(cnn.oCompany.DbServerType, ipDocEntry));
                if (oRecordset.RecordCount > 0)
                {
                    ipTransId = int.Parse(oRecordset.Fields.Item(0).Value.ToString());
                }
                else
                {
                    throw new Exception($"No se ha identificado el pago recibido relacionado a la rendición del gasto.");
                }

                oJournalEntry = (SAPbobsCOM.JournalEntries)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
                oJournalEntry.GetByKey(ipTransId);

                oJournalEntry.UserFields.Fields.Item("U_MSSL_TMP").Value = "003";
                oJournalEntry.UserFields.Fields.Item("U_MSS_REF4").Value = vpTransId.ToString();

                if (oJournalEntry.Update() != 0)
                {
                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);

                    errorMessage = "DI API ERROR (oJournalEntry/Update): [" + errorCode + "] " + errorMessage;
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transferencia_de_fondos,
                        ObjectSubType = 98,
                        ObjectID = ipTransId,
                        ActivityCode = errorCode.ToString(),
                        ActivityMessage = errorMessage
                    };

                    throw new System.Exception(errorMessage);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                cnn.ReleaseComObject(oRecordset);
                oRecordset = null;
                cnn.ReleaseComObject(oJournalEntry);
                oJournalEntry = null;
            }
        }

        private void CargoPorRendicionDocSubType2(DIAPIConnection cnn,
                                                  Company company,
                                                  FundTransac fundTransac,
                                                  bool IsFundFC,
                                                  double dExchRate,
                                                  Expense expense,
                                                  ExpReport expReport,
                                                  User requestUser,
                                                  Policy policy,
                                                  Fund fund,
                                                  int iTimes, // Debido a que este método es llamado recursivamente, se necesita poder detener este proceso en caso caiga en un bucle.
                                                  bool PayNoDoc = false) // Es pago a cuenta                                                  
        {
            string methodName = "MigrarFundTransacs/CargoPorRendicionDocSubType2";
            ServiceActivity activity = null;
            FundTransacDet fundTransacDet;
            List<FundTransacDet> fundTransacDets = new List<FundTransacDet>();

            SAPbobsCOM.Payments oIncomingPayment = null;
            SAPbobsCOM.JournalEntries oJournalEntry = null;

            try
            {
                if (cnn.oCompany.InTransaction == false)
                    cnn.oCompany.StartTransaction();

                iTimes--;
                #region Gasto_directo

                if (string.IsNullOrEmpty(expense.IntegrationCode))
                {
                    throw new System.Exception("El gasto no tiene el código de integración esperado.");
                }

                oJournalEntry = (SAPbobsCOM.JournalEntries)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
                if (oJournalEntry.GetByKey(int.Parse(expense.IntegrationCode)))
                {
                    oIncomingPayment = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oIncomingPayments);

                    //Revisar caso
                    oIncomingPayment.DocDate = expense.DocAccDate.Value; //fecha de contabilización
                    //oIncomingPayment.DocDate = DateTime.Today;
                    oIncomingPayment.DueDate = expense.DocAccDate.Value; //fecha de vencimiento
                    //oIncomingPayment.DueDate = DateTime.Today;
                    oIncomingPayment.TaxDate = expense.DocDate; //fecha del documento
                    //oIncomingPayment.TaxDate = DateTime.Today;
                    oIncomingPayment.CashAccount = policy.BridgeAccount ?? company.DefTempAccount;
                    oIncomingPayment.CashSum = Convert.ToDouble(IsFundFC ? expense.AppliedFC : expense.AppliedSC);
                    oIncomingPayment.DocCurrency = fund.FundCurr;
                    oIncomingPayment.DocRate = IsFundFC ? dExchRate : 0;
                    oIncomingPayment.Remarks = expense.Comments;
                    oIncomingPayment.JournalRemarks = oJournalEntry.Memo;

                    #region Campos de usuario
                    oIncomingPayment.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_TOS").Value = "12"; //Cargo por rendición
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_COS").Value = fund.FundCode ?? fund.Id.ToString();
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                    #endregion
                    #region Campos de usuario - Localización
                    //if (company.IsMSSLocalization)
                    //{
                    //    oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                    //}

                    oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "003";
                    #endregion

                    if (fund.FundType == (int)FundTypeEnum.Caja_chica)
                    {
                        oIncomingPayment.CardCode = fund.AccountCode;
                        oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rAccount;

                        oIncomingPayment.AccountPayments.AccountCode = fund.AccountCode;
                        oIncomingPayment.AccountPayments.SumPaid = Convert.ToDouble(IsFundFC ? expense.AppliedFC : expense.AppliedSC);
                    }
                    else
                    {
                        oIncomingPayment.CardCode = requestUser.EmployCod;
                        oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;

                        if (PayNoDoc == false)
                        {
                            var user = UserDAO.GetUserById(fund.IdOwnUser);

                            oIncomingPayment.Invoices.DocEntry = GetOpeningDocumentDocEntry(cnn, company, fund, user.EmployCod, out SAPbobsCOM.BoRcptInvTypes invoiceType, out int docLine, out decimal debit, out decimal FCDebit);//GetOpeningDocumentDocEntry(cnn, company, fund.Id, out SAPbobsCOM.BoRcptInvTypes invoiceType);
                            oIncomingPayment.Invoices.InvoiceType = invoiceType;
                            oIncomingPayment.Invoices.DocLine = docLine; //1;
                            oIncomingPayment.Invoices.DiscountPercent = 0;

                            oIncomingPayment.Invoices.SumApplied = Convert.ToDouble(expense.AppliedSC);
                            oIncomingPayment.Invoices.AppliedFC = Convert.ToDouble(fundTransac.FCTransAmnt);
                        }

                        oIncomingPayment.ControlAccount = fund.AccountCode;
                    }

                    //var xml = oIncomingPayment.GetAsXML();

                    if (oIncomingPayment.Add() != 0)
                    {
                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);

                        if (errorCode == -10 && iTimes > 0) // DI API ERROR (oIncomingPayment): [-10] Asiento no tiene saldo pendiente 
                        {
                            cnn.ReleaseComObject(oJournalEntry);
                            oJournalEntry = null;
                            cnn.ReleaseComObject(oIncomingPayment);
                            oIncomingPayment = null;

                            // Generamos un pago recibido a cuenta.
                            CargoPorRendicionDocSubType2(cnn,
                            company,
                            fundTransac,
                            IsFundFC,
                            dExchRate,
                            expense,
                            expReport,
                            requestUser,
                            policy,
                            fund,
                            iTimes, true);

                            return;
                        }

                        errorMessage = "DI API ERROR (oIncomingPayment): [" + errorCode + "] " + errorMessage;
                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                            ObjectSubType = fundTransac.TransSubType,
                            ObjectID = fundTransac.Id,
                            ActivityCode = errorCode.ToString(),
                            ActivityMessage = errorMessage
                        };

                        throw new System.Exception(errorMessage);
                    }
                    else
                    {
                        var docEntry = cnn.oCompany.GetNewObjectKey();

                        expense.PaymentDocEntry = docEntry;

                        fundTransac.IsIntegrated = true;
                        fundTransac.IntegrationType = (int)FundTransIntegrationTypeEnum.Pago_recibido;
                        fundTransac.IntegrationDate = DateTime.Now;
                        fundTransac.IntegrationCode = docEntry;
                        fundTransac.UpdateAt = DateTime.Now;
                        fundTransac.IdUpdUser = 0;

                        //Mejora 22 - Añadir estado StatusSAP al abono relacionado al Fondo
                        fundTransac.StatusSAP = 1; // 2: Con Error

                        fundTransacDet = new FundTransacDet()
                        {
                            IdFundTransac = fundTransac.Id,
                            IntegrationDate = DateTime.Now,
                            IntegrationCode = docEntry,
                            IntegrationType = (int)FundTransDetIntegrationTypeEnum.Pago_recibido,
                            IsPayNoDoc = PayNoDoc,
                            IdExpense = expense.Id,
                            IdExpReport = expReport.Id,
                            CreatedAt = DateTime.Now,
                            IdCreaUser = 0,
                            IsDeleted = false
                        };

                        fundTransacDets.Add(FundTransacDAO.CreateFundTransacDet(fundTransacDet));
                    }

                    FundTransacDAO.UpdateFundTransac(fundTransac);
                    ExpenseDAO.UpdateExpense2(expense);

                    if (cnn.oCompany.InTransaction)
                        cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                    ValidatePayNoDocPostTransaction(cnn, fundTransacDets);
                }

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                #endregion

                UpdatingReferencesDocType2(cnn, company, expense.IntegrationCode, int.Parse(expense.PaymentDocEntry), ref activity);

            }
            catch (Exception ex)
            {
                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                msg = $"[MigrarFundTransacs] Transacción N° {fundTransac.Id} no procesada :: {ex.Message}";

                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }

                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                if (activity != null) ActivityDAO.CreateActivity(activity);

                cnn.ReleaseComObject(oJournalEntry);
                oJournalEntry = null;
                cnn.ReleaseComObject(oIncomingPayment);
                oIncomingPayment = null;
            }
        }

        private void UpdatingReferencesDocType2(DIAPIConnection cnn, Company company, string expenseTransId, int ipDocEntry, ref ServiceActivity activity)
        {
            SAPbobsCOM.Recordset oRecordset = null;
            SAPbobsCOM.JournalEntries oJournalEntry = null;

            int ipTransId;
            try
            {
                //Obtenemos el asiento de diario generado por el pago recibido
                oRecordset = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                oRecordset.DoQuery(Queries.GetIncomingPaymentTransIdQuery(cnn.oCompany.DbServerType, ipDocEntry));
                if (oRecordset.RecordCount > 0)
                {
                    ipTransId = int.Parse(oRecordset.Fields.Item(0).Value.ToString());
                }
                else
                {
                    throw new Exception($"No se ha identificado el pago recibido relacionado a la rendición del gasto.");
                }

                oJournalEntry = (SAPbobsCOM.JournalEntries)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
                oJournalEntry.GetByKey(ipTransId);

                oJournalEntry.UserFields.Fields.Item("U_MSSL_TMP").Value = "003";
                oJournalEntry.UserFields.Fields.Item("U_MSS_REF4").Value = expenseTransId;

                if (oJournalEntry.Update() != 0)
                {
                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);

                    errorMessage = "DI API ERROR (oJournalEntry/Update): [" + errorCode + "] " + errorMessage;
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transferencia_de_fondos,
                        ObjectSubType = 98,
                        ObjectID = ipTransId,
                        ActivityCode = errorCode.ToString(),
                        ActivityMessage = errorMessage
                    };

                    throw new System.Exception(errorMessage);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                cnn.ReleaseComObject(oRecordset);
                oRecordset = null;
                cnn.ReleaseComObject(oJournalEntry);
                oJournalEntry = null;
            }
        }


        private void CargoPorRendicionDocSubType3(DIAPIConnection cnn,
                                                  Company company,
                                                  FundTransac fundTransac,
                                                  bool IsFundFC,
                                                  double dExchRate,
                                                  Expense expense,
                                                  ExpReport expReport,
                                                  User requestUser,
                                                  Policy policy,
                                                  Fund fund,
                                                  int iTimes, // Debido a que este método es llamado recursivamente, se necesita poder detener este proceso en caso caiga en un bucle.
                                                  bool PayNoDoc = false) // Es pago a cuenta  
        {
            string methodName = "MigrarFundTransacs/CargoPorRendicionDocSubType3";
            ServiceActivity activity = null;
            FundTransacDet fundTransacDet;
            List<FundTransacDet> fundTransacDets = new List<FundTransacDet>();

            SAPbobsCOM.Payments oIncomingPayment = null;
            try
            {
                if (cnn.oCompany.InTransaction == false)
                    cnn.oCompany.StartTransaction();

                iTimes--;
                #region Reembolso_a_cliente
                oIncomingPayment = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oIncomingPayments);

                //Revisar caso
                oIncomingPayment.DocDate = expense.DocAccDate.Value; //Fecha de Contabilización
                //oIncomingPayment.DocDate = DateTime.Today;
                oIncomingPayment.DueDate = expense.DocAccDate.Value; //Fecha de Vencimiento
                //oIncomingPayment.DueDate = DateTime.Today;
                oIncomingPayment.TaxDate = expense.DocDate; //Fecha de Documento
                //oIncomingPayment.TaxDate = DateTime.Today;
                oIncomingPayment.CashAccount = policy.BridgeAccount ?? company.DefTempAccount;
                oIncomingPayment.CashSum = Convert.ToDouble(IsFundFC ? expense.AppliedFC : expense.AppliedSC);
                oIncomingPayment.DocCurrency = fund.FundCurr;
                oIncomingPayment.DocRate = IsFundFC ? dExchRate : 0;
                oIncomingPayment.Remarks = expense.Comments;
                oIncomingPayment.JournalRemarks = expense.Comments.GetStringBySize(50);/*oJournalEntry.Memo;*/

                #region Campos de usuario
                oIncomingPayment.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                oIncomingPayment.UserFields.Fields.Item("U_SCR_TOS").Value = "12";
                oIncomingPayment.UserFields.Fields.Item("U_SCR_COS").Value = fund.FundCode ?? fund.Id.ToString();
                oIncomingPayment.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                #endregion
                #region Campos de usuario - Localización
                if (company.IsMSSLocalization)
                {
                    oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                }
                #endregion

                if (fund.FundType == (int)FundTypeEnum.Caja_chica)
                {
                    oIncomingPayment.CardCode = fund.AccountCode;
                    oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rAccount;

                    oIncomingPayment.AccountPayments.AccountCode = fund.AccountCode;
                    oIncomingPayment.AccountPayments.SumPaid = Convert.ToDouble(IsFundFC ? expense.AppliedFC : expense.AppliedSC);
                }
                else
                {
                    oIncomingPayment.CardCode = requestUser.EmployCod;
                    oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;

                    if (PayNoDoc == false)
                    {
                        var user = UserDAO.GetUserById(fund.IdOwnUser);

                        oIncomingPayment.Invoices.DocEntry = GetOpeningDocumentDocEntry(cnn, company, fund, user.EmployCod, out SAPbobsCOM.BoRcptInvTypes invoiceType, out int docLine, out decimal debit, out decimal FCDebit);//GetOpeningDocumentDocEntry(cnn, company, fund.Id, out SAPbobsCOM.BoRcptInvTypes invoiceType);
                        oIncomingPayment.Invoices.InvoiceType = invoiceType;
                        oIncomingPayment.Invoices.DocLine = docLine; //1;
                        oIncomingPayment.Invoices.DiscountPercent = 0;

                        oIncomingPayment.Invoices.SumApplied = Convert.ToDouble(expense.AppliedSC);
                        oIncomingPayment.Invoices.AppliedFC = Convert.ToDouble(fundTransac.FCTransAmnt);
                    }

                    oIncomingPayment.ControlAccount = fund.AccountCode;
                }

                //var xml = oIncomingPayment.GetAsXML();

                if (oIncomingPayment.Add() != 0)
                {
                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);

                    if (errorCode == -10 && iTimes > 0) // DI API ERROR (oIncomingPayment): [-10] Asiento no tiene saldo pendiente 
                    {
                        cnn.ReleaseComObject(oIncomingPayment);
                        oIncomingPayment = null;
                        return;
                    }

                    errorMessage = $"DI API ERROR (oIncomingPayment) :: Fondo N° {fund.FundCode} :: [{errorCode}] {errorMessage}";
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        ActivityCode = errorCode.ToString(),
                        ActivityMessage = errorMessage
                    };

                    throw new System.Exception(errorMessage);
                }
                else
                {
                    var docEntry = cnn.oCompany.GetNewObjectKey();

                    expense.PaymentDocEntry = docEntry;

                    fundTransac.IsIntegrated = true;
                    fundTransac.IntegrationType = (int)FundTransIntegrationTypeEnum.Pago_recibido;
                    fundTransac.IntegrationDate = DateTime.Now;
                    fundTransac.IntegrationCode = docEntry;
                    fundTransac.UpdateAt = DateTime.Now;
                    fundTransac.IdUpdUser = 0;

                    //Mejora 22 - Añadir estado StatusSAP al abono relacionado al Fondo
                    fundTransac.StatusSAP = 1; // 1: Migrado 2: Con Error

                    fundTransacDet = new FundTransacDet()
                    {
                        IdFundTransac = fundTransac.Id,
                        IntegrationDate = DateTime.Now,
                        IntegrationCode = docEntry,
                        IntegrationType = (int)FundTransDetIntegrationTypeEnum.Pago_recibido,
                        IsPayNoDoc = PayNoDoc,
                        IdExpense = expense.Id,
                        IdExpReport = expReport.Id,
                        CreatedAt = DateTime.Now,
                        IdCreaUser = 0,
                        IsDeleted = false
                    };

                    fundTransacDets.Add(FundTransacDAO.CreateFundTransacDet(fundTransacDet));
                }

                FundTransacDAO.UpdateFundTransac(fundTransac);
                ExpenseDAO.UpdateExpense2(expense);

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                ValidatePayNoDocPostTransaction(cnn, fundTransacDets);
                #endregion
            }
            catch (Exception ex)
            {
                msg = $"[MigrarFundTransacs] Transacción N° {fundTransac.Id} no procesada :: {ex.Message}";

                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);


                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                if (activity != null) ActivityDAO.CreateActivity(activity);

                //cnn.ReleaseComObject(oJournalEntry);
                //oJournalEntry = null;
                cnn.ReleaseComObject(oIncomingPayment);
                oIncomingPayment = null;
            }
        }

        private void Abono(DIAPIConnection cnn, Company company, ref FundTransac fundTransac)
        {
            string methodName = "MigrarFundTransacs/Abono";
            Fund fund;
            Policy policy;
            User ownerUser, reqUser = null, appUser = null;
            TpFund tpFund;
            BPartner bPartner = null;
            FundRequest fundRequest;
            FundTransacDet fundTransacDet = null;
            ServiceActivity activity = null;
            MailModel mailModel = null;
            SeriesNumber series = null;
            bool IsFundFC = false;
            double dExchRate = 0;

            SAPbobsCOM.Documents oPurchaseInvoice = null;
            SAPbobsCOM.Payments oVendorPayments = null;
            try
            {
                fund = FundDAO.GetFundById(fundTransac.IdFund, true);
                ownerUser = UserDAO.GetUserById(fund.IdOwnUser, true);
                policy = PolicyDAO.GetPolicyById(fund.IdPolicy, true);
                series = SeriesNumberDAO.list(company.Id.ToString(), (int)SeriesNumberDocumentTypeEnum.Facturas_Desembolso, (int)SeriesNumberDocSubTypeEnum.No_Type).First();

                tpFund = fund.IdTpFund.HasValue ? TpFundDAO.GetTpFundById(fund.IdTpFund.Value) : null;
                fundRequest = fund.IdFundRequest.HasValue ? FundReqDAO.GetFundRequestById(fund.IdFundRequest.Value) : null;
                if (fundRequest != null)
                {
                    reqUser = fundRequest.IdCreaUser != 0 ? UserDAO.GetUserById(fundRequest.IdCreaUser) : null;
                    appUser = fundRequest.IdApprover.HasValue ? UserDAO.GetUserById(fundRequest.IdApprover.Value) : null;
                }
                if (tpFund != null)
                {
                    bPartner = BPartnerDAO.GetBPartnerById(tpFund.IdBPartner);
                }
                else if (fundRequest != null && (fundRequest.IdBPartner ?? 0) != 0)
                {
                    bPartner = BPartnerDAO.GetBPartnerById(fundRequest.IdBPartner.Value);
                }

                if (!cnn.oCompany.InTransaction)
                    cnn.oCompany.StartTransaction();

                IsFundFC = !(fund.FundCurr == company.MainCurrency);

                if (IsFundFC && (fundTransac.TransRate ?? 0) == 0)
                {
                    dExchRate = Convert.ToDouble(GetCurrencyRate(cnn, fund.FundCurr, fundTransac.CreatedAt));
                }
                else
                {
                    dExchRate = Convert.ToDouble(fundTransac.TransRate ?? 0);
                }

                if (fundTransac.ActPaymntAssess ?? company.ActPaymntAssess)
                {
                    if (string.IsNullOrEmpty(fundTransac.PaymentDocEntry))
                    {
                        //var FCTransAmnt = Math.Round(fundTransac.FCTransAmnt, company.NumberDecimal);
                        //var LCTransAmnt = fundTransac.TransAmnt == 0 && FCTransAmnt != 0 ? ConvertToLocalCurr(FCTransAmnt, fundTransac.TransRate, company.NumberDecimal) : Math.Round(fundTransac.TransAmnt, company.NumberDecimal);

                        bool bChangeDocDate = ChangeDateOfDocument(cnn, company, fundTransac.TransDate);

                        if (bChangeDocDate)
                        {
                            throw new System.Exception($"Período Contable ({fundTransac.TransDate.ToString("MMMM")}) cerrado, actualice las fechas de contabilización de los gastos a migrar al SAP.");
                        }

                        oPurchaseInvoice = (SAPbobsCOM.Documents)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseInvoices);

                        if (company.DefDocSeries2.HasValue) oPurchaseInvoice.Series = company.DefDocSeries2.Value  /*112*/;
                        oPurchaseInvoice.CardCode = (fundRequest != null && !string.IsNullOrEmpty(fundRequest.SupplierCode)) ? fundRequest.SupplierCode : ownerUser.EmployCod;
                        oPurchaseInvoice.DocDate = bChangeDocDate ? DateTime.Today : fundTransac.TransAccDate; //Mejora Fecha de Contabilización
                        oPurchaseInvoice.DocDueDate = bChangeDocDate ? DateTime.Today : fundTransac.TransDate;
                        oPurchaseInvoice.TaxDate = bChangeDocDate ? DateTime.Today : fundTransac.TransDate;
                        oPurchaseInvoice.DocCurrency = fundTransac.TransCurr;
                        oPurchaseInvoice.DocType = SAPbobsCOM.BoDocumentTypes.dDocument_Service;
                        oPurchaseInvoice.DocRate = Convert.ToDouble(((fundTransac.TransRate ?? 0) != 0) ? fundTransac.TransRate.Value : 1);
                        oPurchaseInvoice.DocTotal = Convert.ToDouble(fundTransac.SCTransAmnt);
                        oPurchaseInvoice.DocTotalFc = Convert.ToDouble(IsFundFC ? fundTransac.FCTransAmnt : 0);
                        oPurchaseInvoice.Comments = fund.Comments;
                        oPurchaseInvoice.ControlAccount = (fund.FundCurr == company.MainCurrency) ? company.DefAccount5 : company.DefAccount6; /* DE REMM: "46998034" : "46998035"*///" DE GALILEA: 4611101004" : "4611101005"; /*policy.AcctCode*//
                                                                                                                                                                                    //oPurchaseInvoice.Reference1 = fund.FundCode;
                        oPurchaseInvoice.NumAtCard = $"{series.FolioPref}-{series.NextNumber}";
                        //oPurchaseInvoice.NumAtCard = fund.FundCode;
                        oPurchaseInvoice.Reference2 = ownerUser.EmployCod.GetStringBySize(11);
                        oPurchaseInvoice.JournalMemo = fund.Comments.GetStringBySize(50);
                        oPurchaseInvoice.Indicator = "DI";
                        //Serie y correlativo de la solicitud en los campos del sistema y de usuario (localizacion)
                        oPurchaseInvoice.FolioPrefixString = series.FolioPref;
                        oPurchaseInvoice.FolioNumber = series.NextNumber;
                        //oPurchaseInvoice.FolioPrefixString = GetFolioPrefFromString(fund.FundCode);
                        //oPurchaseInvoice.FolioNumber = GetFolioNumFromString(fund.FundCode);

                        //Serie y correlativo de la solicitud en los campos del sistema y de usuario (localizacion)
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FPC").Value = series.FolioPref;
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FNC").Value = series.NextNumber.ToString();
                        //oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FPC").Value = GetFolioPrefFromString(fund.FundCode);
                        //oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FNC").Value = GetFolioNumFromString(fund.FundCode).ToString();

                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TOP").Value = "99";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TBI").Value = "C";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_CBS").Value = "5";

                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_ORPT").Value = "S"; // Campo que debería crear cada portal para así determinar de qué portal proviene el documento.

                        oPurchaseInvoice.UserFields.Fields.Item("U_SCR_MGD").Value = "N";
                        oPurchaseInvoice.UserFields.Fields.Item("U_SCR_COS").Value = fund.FundCode ?? fund.Id.ToString();
                        oPurchaseInvoice.UserFields.Fields.Item("U_SCR_COT").Value = fundTransac.Id.ToString();
                        oPurchaseInvoice.UserFields.Fields.Item("U_SCR_DTS").Value = "01";  // 01 Fondos, 02 Gastos, 03 Informe de gastos

                        //CAMPOS DEL REGISTRO DE COMPRAS POR DEFECTO 10012022 - GALEMAN - TRANSPORTADORA CALLAO
                        //oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TPCP").Value = "69";
                        //oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TACT").Value = "N";

                        if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Apertura)
                        {
                            oPurchaseInvoice.UserFields.Fields.Item("U_SCR_TOS").Value = fund.FundType == (int)FundRequestTypeEnum.Caja_chica ? "2" :
                                                       fund.FundType == (int)FundRequestTypeEnum.Entrega_a_rendir ? "1" :
                                                       fund.FundType == (int)FundRequestTypeEnum.Vale_provisional ? "3" : string.Empty;
                        }
                        if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Abono_automático)
                        {
                            oPurchaseInvoice.UserFields.Fields.Item("U_SCR_TOS").Value = "11";
                        }
                        if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Rendición)
                        {
                            oPurchaseInvoice.UserFields.Fields.Item("U_SCR_TOS").Value = "14";
                        }
                        if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Ninguno)
                        {
                            oPurchaseInvoice.UserFields.Fields.Item("U_SCR_TOS").Value = "15";
                        }


                        #region CAMPO DE USUARIO REM
                        if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                        {
                            //CAMPOS DE USUARIO DE REM
                            ///Solo por ser REM, la siguiente línea se efectúa a solicitud de KARINA el día 26/06/2020
                            ///Consultar documentos de observaciones enviados en el mismo mes.
                            if (fundRequest != null && fundRequest.FundType == (int)FundTypeEnum.Vale_provisional)
                            {
                                oPurchaseInvoice.FolioPrefixString = GetFolioPrefFromString(fundRequest.Code);
                                oPurchaseInvoice.FolioNumber = GetFolioNumFromString(fundRequest.Code);
                                oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FPC").Value = GetFolioPrefFromString(fundRequest.Code);
                                oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FNC").Value = GetFolioNumFromString(fundRequest.Code).ToString();
                            }

                            // FIN DEL AJUSTE

                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_NREQ").Value = fund.FundCode ?? string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_WRE_Migrado").Value = "N";
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TPGT").Value = fund.FundType == (int)FundTypeEnum.Vale_provisional ? "GC" : "GE";
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_SLPU").Value = reqUser != null ? reqUser.AliasName : string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_APPU").Value = appUser != null ? appUser.AliasName : string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_CDSN").Value = bPartner != null ? bPartner.CardCode : string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_NMSN").Value = bPartner != null ? bPartner.CardName : string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_CDOS").Value = tpFund != null ? tpFund.OrderCode + "-" + tpFund.OrderName : fundRequest == null ? string.Empty : fundRequest.OrderCode + "-" + fundRequest.OrderName;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_NROPF").Value = tpFund != null ? tpFund.TpFundCode : string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_NROSF").Value = fundRequest != null && !string.IsNullOrEmpty(fundRequest.Code) ? fundRequest.Code : string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_FCPF").Value = fund.CreatedAt;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_PRFD").Value = tpFund != null ? "Y" : "N";
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_MNPF").Value = tpFund != null ? tpFund.FundCurr : fund.FundCurr;//string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_SCR_TOS").Value = fund.FundType == (int)FundRequestTypeEnum.Entrega_a_rendir ? "1" :
                                        fund.FundType == (int)FundRequestTypeEnum.Caja_chica ? "2" :
                                        fund.FundType == (int)FundRequestTypeEnum.Vale_provisional ? "3" : string.Empty;
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSS_ABOR").Value = tpFund != null ? tpFund.EmployName : string.Empty;
                        }
                        #endregion

                        oPurchaseInvoice.Lines.Currency = fundTransac.TransCurr;
                        if ((fundTransac.TransRate ?? 0) != 0) oPurchaseInvoice.Lines.Rate = Convert.ToDouble(fundTransac.TransRate.Value); // No debe ser cero
                        oPurchaseInvoice.Lines.TaxCode = company.DefTaxCode;
                        oPurchaseInvoice.Lines.LineTotal = Convert.ToDouble(fundTransac.SCTransAmnt);
                        oPurchaseInvoice.Lines.RowTotalFC = Convert.ToDouble(IsFundFC ? fundTransac.FCTransAmnt : 0);
                        oPurchaseInvoice.Lines.AccountCode = policy.BridgeAccount ?? company.DefTempAccount;
                        oPurchaseInvoice.Lines.ItemDescription = "FONDO TIPO " + Enum.GetName(typeof(FundTypeEnum), fund.FundType).Replace("_", " ").ToUpper();

                        var xml = oPurchaseInvoice.GetAsXML(); // Testing

                        if (oPurchaseInvoice.Add() != 0)
                        {
                            cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                            errorMessage = $"DI API ERROR (oPurchaseInvoice) :: Fondo N° {fund.FundCode} :: [{errorCode}] {errorMessage}";

                            activity = new ServiceActivity()
                            {
                                IdCompany = company.Id,
                                ActivityType = (int)ActivityTypeEnum.Error,
                                ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                                ObjectSubType = fundTransac.TransSubType,
                                ObjectID = fundTransac.Id,
                                ActivityCode = errorCode.ToString(),
                                ActivityMessage = errorMessage
                            };

                            throw new System.Exception(errorMessage);
                        }
                        else
                        {
                            var docEntry = cnn.oCompany.GetNewObjectKey();
                            UpdateSeriesNumber(success: true, series);
                            UpdateFundTransac(success: true, ref fundTransac, ref fundTransacDet, company.ActPaymntAssess, (int)FundTransIntegrationTypeEnum.Factura_de_proveedor, docEntry);
                        }
                    }
                }
                else
                {
                    bool bChangeDocDate = ChangeDateOfDocument(cnn, company, fundTransac.TransDate);

                    if (bChangeDocDate)
                    {
                        throw new System.Exception($"Período Contable ({fundTransac.TransDate.ToString("MMMM")}) cerrado, actualice las fechas de contabilización de los gastos a migrar al SAP.");
                    }

                    //Generamos un pago efectuado a la cuenta asociada (ER) / no asociada (CC)
                    oVendorPayments = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);

                    //Mejora actualización de fechas para Creación de Fondos
                    oVendorPayments.DocDate = bChangeDocDate ? DateTime.Today : fundTransac.TransAccDate; //Fecha Contabilización igual a la fecha de la transacción de apertura
                    //oVendorPayments.DocDate = bChangeDocDate ? DateTime.Today : fundTransac.CreatedAt;
                    oVendorPayments.DueDate = bChangeDocDate ? DateTime.Today : fundTransac.TransAccDate;
                    oVendorPayments.TaxDate = bChangeDocDate ? DateTime.Today : fundTransac.TransDate; //Fecha Documento igual a la fecha de la trasancción de apertura
                    //oVendorPayments.TaxDate = bChangeDocDate ? DateTime.Today : fundTransac.CreatedAt;

                    switch ((FundTransPaymentMethodEnum)fundTransac.PaymentMethod)
                    {
                        case FundTransPaymentMethodEnum.Transferencia:
                            oVendorPayments.TransferAccount = fundTransac.AccountCode;
                            oVendorPayments.TransferDate = fundTransac.TransDate;
                            oVendorPayments.TransferReference = fundTransac.OperationCode;
                            oVendorPayments.TransferSum = Convert.ToDouble(IsFundFC ? fundTransac.FCTransAmnt : fundTransac.SCTransAmnt);
                            break;
                        case FundTransPaymentMethodEnum.Ninguno:
                        case FundTransPaymentMethodEnum.Efectivo:
                        //case FundTransPaymentMethodEnum.Cheque: //Medio de pago Cheque pendiente
                        //case FundTransPaymentMethodEnum.Deposito: //Medio de pago Deposito pendiente
                        default:
                            oVendorPayments.CashAccount = fundTransac.AccountCode;
                            oVendorPayments.CashSum = Convert.ToDouble(IsFundFC ? fundTransac.FCTransAmnt : fundTransac.SCTransAmnt);
                            break;
                    }

                    oVendorPayments.DocCurrency = fundTransac.TransCurr;
                    oVendorPayments.DocRate = IsFundFC ? dExchRate : 0;
                    oVendorPayments.Remarks = fund.Comments;
                    oVendorPayments.JournalRemarks = fund.Comments.GetStringBySize(50);

                    if (fund.FundType == (int)FundTypeEnum.Caja_chica)
                    {
                        oVendorPayments.CardCode = fund.AccountCode;
                        oVendorPayments.DocType = SAPbobsCOM.BoRcptTypes.rAccount;

                        oVendorPayments.AccountPayments.AccountCode = fund.AccountCode;
                        oVendorPayments.AccountPayments.SumPaid = Convert.ToDouble(IsFundFC ? fundTransac.FCTransAmnt : fundTransac.SCTransAmnt);

                        if (policy.CashFlowItem.HasValue)
                        {
                            oVendorPayments.PrimaryFormItems.SetCurrentLine(0);
                            oVendorPayments.PrimaryFormItems.PaymentMeans = (FundTransPaymentMethodEnum)fundTransac.PaymentMethod == FundTransPaymentMethodEnum.Transferencia ? SAPbobsCOM.PaymentMeansTypeEnum.pmtBankTransfer : SAPbobsCOM.PaymentMeansTypeEnum.pmtCash;
                            oVendorPayments.PrimaryFormItems.JDTLineId = 0;
                            oVendorPayments.PrimaryFormItems.CashFlowLineItemID = policy.CashFlowItem.Value;
                            oVendorPayments.PrimaryFormItems.CheckNumber = "";
                            oVendorPayments.PrimaryFormItems.AmountLC = Convert.ToDouble(/*IsFundFC ? fundTransac.FCTransAmnt : */fundTransac.SCTransAmnt);
                            oVendorPayments.PrimaryFormItems.AmountFC = Convert.ToDouble(fundTransac.FCTransAmnt);
                            oVendorPayments.PrimaryFormItems.Add();
                        }
                    }
                    else
                    {
                        oVendorPayments.CardCode = (fundRequest != null && !string.IsNullOrEmpty(fundRequest.SupplierCode)) ? fundRequest.SupplierCode : ownerUser.EmployCod;
                        oVendorPayments.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;
                        oVendorPayments.ControlAccount = fund.AccountCode;
                    }

                    #region Campos de usuario - SICER
                    oVendorPayments.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    oVendorPayments.UserFields.Fields.Item("U_SCR_COS").Value = fund.FundCode ?? fund.Id.ToString();
                    oVendorPayments.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                    if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Apertura)
                    {
                        oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = fund.FundType == (int)FundRequestTypeEnum.Caja_chica ? "2" :
                                                   fund.FundType == (int)FundRequestTypeEnum.Entrega_a_rendir ? "1" :
                                                   fund.FundType == (int)FundRequestTypeEnum.Vale_provisional ? "3" : string.Empty;
                    }
                    if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Abono_automático)
                    {
                        oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = "11"; // Liquidación de fondo
                    }
                    if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Rendición)
                    {
                        oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = "14"; // Abono por rendición
                    }
                    if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Ninguno)
                    {
                        oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = "15"; // Abono manual
                    }
                    #endregion

                    #region Campos de usuario - Localización
                    if (company.IsMSSLocalization)
                    {
                        switch ((FundTransPaymentMethodEnum)fundTransac.PaymentMethod)
                        {
                            case FundTransPaymentMethodEnum.Ninguno:
                            case FundTransPaymentMethodEnum.Efectivo:
                                oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                                break;
                            case FundTransPaymentMethodEnum.Transferencia:
                                oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "003";
                                break;
                                //case FundTransPaymentMethodEnum.Deposito //Metodo de Paso Deposito pendiente
                        }
                    }
                    #endregion

                    if (oVendorPayments.Add() != 0)
                    {
                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                        errorMessage = $"DI API ERROR (oVendorPayments) :: Fondo N° {fund.FundCode} :: [{errorCode}] {errorMessage}";
                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                            ObjectSubType = fundTransac.TransSubType,
                            ObjectID = fundTransac.Id,
                            ActivityCode = errorCode.ToString(),
                            ActivityMessage = errorMessage
                        };

                        if (cnn.oCompany.InTransaction)
                            cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                        throw new System.Exception(errorMessage);
                    }
                    else
                    {
                        var docEntry = cnn.oCompany.GetNewObjectKey();
                        UpdateFundTransac(success: true, ref fundTransac, ref fundTransacDet, company.ActPaymntAssess, (int)FundTransIntegrationTypeEnum.Pago_efectuado, docEntry);
                    }

                    // Enviamos el correo electrónico de confirmación de pago: 

                    if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Apertura) // MENSAJE POR APERTURA DE FONDO
                    {
                        mailModel = new MailModel()
                        {
                            To = ownerUser.Email,
                            ToName = ownerUser.FirstName.ToTitleCase(),
                            From = null,
                            IdCompany = company.Id,
                            BodyMessage = new string[] {
                                            fundRequest != null ? $"El importe de su solicitud con código {fundRequest.Code} ha sido procesado.": "",
                                            "",
                                            "Se le ha asignado un nuevo fondo de tipo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower) + ".",
                                            "",
                                            "▪ Código           : " + fund.FundCode ?? "No especificado",
                                            "▪ Nombre           : " + fund.FundName ?? "No especificado",
                                            "▪ Monto disponible : " + string.Format("{0} {1}", fundTransac.TransCurr, (fundTransac.TransCurr != company.MainCurrency ? fundTransac.FCTransAmnt : fundTransac.TransAmnt).ToString("N" + company.NumberDecimal)),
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
                    else if (fundTransac.TransSubType == (int)FundTransSubTypeEnum.Rendición)
                    {
                        var expReport = ExpReportDAO.GetExpReportById(fundTransac.IdExpReport ?? 0);
                        if (expReport != null)
                        {
                            mailModel = new MailModel()
                            {
                                To = ownerUser.Email,
                                ToName = ownerUser.FirstName.ToTitleCase(),
                                From = null,
                                IdCompany = company.Id,
                                BodyMessage = new string[] {
                                            "El abono por el excedente especificado en el informe de gastos relacionado a su fondo " + fund.FundType.GetEnumName(typeof(FundTypeEnum), EnumStringFormat.ToLower) + " ha sido procesado.",
                                            "",
                                            "▪ Código de informe    : " + expReport.ReportNbr ?? "No especificado",
                                            "▪ Código de fondo      : " + fund.FundCode ?? "No especificado",
                                            "▪ Importe abonado      : " + string.Format("{0} {1}", fundTransac.TransCurr, (fundTransac.TransCurr != company.MainCurrency ? fundTransac.FCTransAmnt : fundTransac.TransAmnt).ToString("N" + company.NumberDecimal)),
                                            "▪ Fecha de operación   : " + (fundTransac.TransDate).ToString("dd/MM/yyyy"),
                                            "▪ Referencia           : " + fundTransac.OperationCode ?? "No especificado",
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
                    }
                    else // MENSAJE POR CUALQUIER OTRO TIPO DE ABONO REALIZADO
                    {
                        //fund = FundDAO.GetFundById(fundTransac.IdFund, true);
                        mailModel = new MailModel()
                        {
                            To = ownerUser.Email,
                            ToName = ownerUser.FirstName.ToTitleCase(),
                            From = null,
                            IdCompany = company.Id,
                            BodyMessage = new string[] {
                                            $"Un nuevo abono en su fondo con código {fund.FundCode} ha sido efectuado. ",
                                            "",
                                            "▪ Nombre del fondo     : " + fund.FundName ?? "No especificado",
                                            "▪ Importe abonado      : " + string.Format("{0} {1}", fund.FundCurr, (fundTransac.TransCurr != company.MainCurrency ? fundTransac.FCTransAmnt : fundTransac.TransAmnt).ToString("N" + company.NumberDecimal)),
                                            "▪ Fecha de operación   : " + (fundTransac.TransDate).ToString("dd/MM/yyyy"),
                                            "▪ Referencia           : " + fundTransac.OperationCode ?? "No especificado",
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

                    if (mailModel != null) NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);
                }

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
            }
            catch (Exception ex)
            {
                msg = $"[MigrarFundTransacs] Transacción N° {fundTransac.Id} no procesada :: {ex.Message}";
                if (activity == null || (activity != null && activity.ActivityType != (int)ActivityTypeEnum.Error))
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Transacción_de_fondo,
                        ObjectSubType = fundTransac.TransSubType,
                        ObjectID = fundTransac.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }

                UpdateFundTransac(success: false, ref fundTransac, ref fundTransacDet, company.ActPaymntAssess);

                if (cnn.oCompany.InTransaction)
                    cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);


                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                if (activity != null) ActivityDAO.CreateActivity(activity);

                cnn.ReleaseComObject(oPurchaseInvoice);
                oPurchaseInvoice = null;
                cnn.ReleaseComObject(oVendorPayments);
                oVendorPayments = null;
            }
        }

        private static void UpdateFundTransac(bool success, ref FundTransac fundTransac, ref FundTransacDet fundTransacDet, bool ActPaymntAssess, int integrationType = 0, string docEntry = "")
        {
            if (success)
            {
                fundTransac.IdUpdUser = 0;
                fundTransac.IntegrationDate = DateTime.Now;
                fundTransac.IntegrationCode = docEntry;
                fundTransac.IntegrationType = integrationType;

                //Mejora 22 - Añadir estado StatusSAP al abono relacionado al Fondo
                fundTransac.StatusSAP = 1; // 1: Migrado

                if ((FundTransIntegrationTypeEnum)integrationType == FundTransIntegrationTypeEnum.Pago_recibido
                    || (FundTransIntegrationTypeEnum)integrationType == FundTransIntegrationTypeEnum.Pago_efectuado)
                {
                    fundTransac.PaymentDocEntry = docEntry;
                }

                if ((fundTransac.ActPaymntAssess ?? ActPaymntAssess) && fundTransac.TransType == (int)FundTransTypeEnum.Abono)
                {
                    //Se cambiará a true cuando el pago se haya realizado. Esto tiene efecto en varios triggers de la BD.
                    fundTransac.IsIntegrated = false;
                }
                else
                {
                    fundTransac.IsIntegrated = true;
                }

                fundTransacDet = new FundTransacDet()
                {
                    IdFundTransac = fundTransac.Id,
                    IntegrationDate = DateTime.Now,
                    IntegrationCode = docEntry,
                    IntegrationType = integrationType,
                    IdExpense = null,
                    IdExpReport = null,
                    CreatedAt = DateTime.Now,
                    IdCreaUser = 0,
                    IsDeleted = false
                };

                fundTransacDet = FundTransacDAO.CreateFundTransacDet(fundTransacDet);
            }
            else
            {
                fundTransac.IdUpdUser = 0;
                fundTransac.IsIntegrated = false;
                fundTransac.IntegrationDate = null;
                fundTransac.IntegrationCode = null;
                fundTransac.IntegrationType = null;
                fundTransac.IsDeleted = true;

                //Mejora 22 - Añadir estado StatusSAP al abono relacionado al Fondo
                fundTransac.StatusSAP = 2; // 1: Con Error

                if (fundTransacDet != null) FundTransacDAO.DeleteFundTransacDet(fundTransacDet);
                fundTransacDet = null;
            }

            fundTransac = FundTransacDAO.UpdateFundTransac(fundTransac);
        }

        private static void UpdateSeriesNumber(bool success, SeriesNumber serie)
        {
            if (success)
            {
                serie.NextNumber++;

                SeriesNumberDAO.UpdateSeriesNumber(serie);
            }
        }

        private int GetOpeningDocumentDocEntry(DIAPIConnection cnn, Company company, Fund fund, string employCod, out SAPbobsCOM.BoRcptInvTypes invoiceType, out int docLine, out decimal debit, out decimal FCDebit)
        {
            List<FundTransac> ftList = new List<FundTransac>();
            List<FundTransacDet> ftdList = new List<FundTransacDet>();
            FundTransac openingTransac = new FundTransac();
            FundTransacDet fundTransacDet = new FundTransacDet();
            SAPbobsCOM.Recordset oRecordset = null;
            int transId = 0;
            docLine = 0;

            try
            {
                ftList = FundTransacDAO.GetFundTransactions(idFund: fund.Id.ToString(), transType: "1"); // Solo transacciones de tipo "Abono"
                openingTransac = (from ft in ftList
                                  where ft.TransSubType == (int)FundTransSubTypeEnum.Apertura
                                  orderby ft.Id ascending
                                  select ft).FirstOrDefault();

                if (company.ActPaymntAssess)
                {
                    invoiceType = SAPbobsCOM.BoRcptInvTypes.it_JournalEntry;
                    ftdList = FundTransacDAO.GetFundTransacDetails(idFundTransac: openingTransac.Id.ToString(), integrationType: "5"); // FundTransDetIntegrationTypeEnum.Registro_en_el_diario == 5                    

                    fundTransacDet = (from ftd in ftdList
                                      orderby ftd.Id ascending
                                      select ftd).FirstOrDefault();

                    transId = int.Parse(fundTransacDet == null || string.IsNullOrEmpty(fundTransacDet.IntegrationCode) ? "0" : fundTransacDet.IntegrationCode);

                    if ((fundTransacDet == null || string.IsNullOrEmpty(fundTransacDet.IntegrationCode))
                        && openingTransac.IntegrationType == (int)FundTransIntegrationTypeEnum.Registro_en_el_diario
                        && string.IsNullOrEmpty(openingTransac.IntegrationCode) == false)
                    {
                        transId = int.Parse(openingTransac.IntegrationCode);
                    }
                }
                else
                {
                    //invoiceType = SAPbobsCOM.BoRcptInvTypes.it_DownPayment;
                    //Obtenemos el código de asiento del pago efectuado. Lo que pagamos finalmente es el asiento del pago, no el pago efectuado en sí.
                    invoiceType = SAPbobsCOM.BoRcptInvTypes.it_JournalEntry;
                    ftdList = FundTransacDAO.GetFundTransacDetails(idFundTransac: openingTransac.Id.ToString(), integrationType: "1"); // FundTransDetIntegrationTypeEnum.Pago_efectuado == 1


                    fundTransacDet = (from ftd in ftdList
                                      orderby ftd.Id ascending
                                      select ftd).FirstOrDefault();

                    if (int.TryParse(fundTransacDet == null ? "" : fundTransacDet.IntegrationCode, out int docEntry))
                    {
                        oRecordset = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        oRecordset.DoQuery(Queries.GetOutgoingPaymentTransIdQuery(cnn.oCompany.DbServerType, docEntry));

                        if (oRecordset.RecordCount > 0)
                        {
                            transId = int.Parse(oRecordset.Fields.Item(0).Value.ToString());
                        }
                        else
                        {
                            throw new Exception($"No se ha identificado el pago efectuado relacionado a la apertura de fondo. Fondo {fund.FundCode} [#{fund.Id}]");
                        }
                    }
                }

                if (transId == 0)
                {
                    throw new Exception($"No se ha identificado el {(company.ActPaymntAssess ? "asiento de diario" : "pago efectuado")} relacionado a la apertura de fondo. Fondo {fund.FundCode} [#{fund.Id}]");
                }
                else
                {
                    cnn.ReleaseComObject(oRecordset);
                    oRecordset = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    oRecordset.DoQuery(Queries.GetLineIdAndTotalJournalEntry(cnn.oCompany.DbServerType, employCod.Trim(), transId));
                    // Obtenemos la línea del asiento correspondiente
                    if (oRecordset.RecordCount > 0)
                    {
                        docLine = int.Parse(oRecordset.Fields.Item("Line_ID").Value.ToString());
                        debit = decimal.Parse(oRecordset.Fields.Item("Debit").Value.ToString());
                        FCDebit = decimal.Parse(oRecordset.Fields.Item("FCDebit").Value.ToString());
                    }
                    else
                    {
                        throw new Exception($"No se ha identificado la línea del asiento con el ShortName y TransId especificados: [{employCod}] y [{transId}] respectivamente. Fondo {fund.FundCode} [#{fund.Id}]");
                    }
                }

                return transId;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                cnn.ReleaseComObject(oRecordset);
                oRecordset = null;
            }
        }

        private void ValidatePayNoDocPostTransaction(DIAPIConnection cnn, List<FundTransacDet> fundTransacDets)
        {
            SAPbobsCOM.Recordset oRecordset = null;
            int docEntry;
            foreach (var item in fundTransacDets)
            {
                if (item.IsPayNoDoc == true) continue;
                if (item.IntegrationType != (int)FundTransDetIntegrationTypeEnum.Pago_recibido) continue;

                docEntry = int.Parse(item.IntegrationCode);
                try
                {
                    oRecordset = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    oRecordset.DoQuery(Queries.GetPayNoDocIncomingPaymentQuery(cnn.oCompany.DbServerType, docEntry));

                    if (oRecordset.RecordCount > 0)
                    {
                        if (oRecordset.Fields.Item(0).Value.ToString() == "Y")
                        {
                            item.IsPayNoDoc = true;
                            item.UpdateAt = DateTime.Today;
                            item.IdUpdUser = 0; //SYSTEM

                            FundTransacDAO.UpdateFundTransacDet(item);
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    cnn.ReleaseComObject(oRecordset);
                    oRecordset = null;
                }
            }
        }

    }
}
