using LibMSSLocalizacion;
using Newtonsoft.Json.Linq;
using SICER.EXT.TOSAP.Herramientas;
using SICER.EXT.TOSAP.Libreria.Dao;
using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.DTOs;
using SICER.EXT.TOSAP.Libreria.Enums.Domains;
using SICER.EXT.TOSAP.Libreria.Enums.Others;
using SICER.EXT.TOSAP.Libreria.Extensions;
using SICER.EXT.TOSAP.Libreria.Helpers;
using SICER.EXT.TOSAP.Libreria.Models;
using SICER.EXT.TOSAP.Libreria.SAP.DIAPI;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.XsMethods;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSAP.Procesos
{
    class MigrarInformesDeGasto : Useful
    {
        public MigrarInformesDeGasto()
        {
            string methodName = "MigrarInformesDeGasto/MigrarInformesDeGasto";
            List<ExpReport> expReportList;
            try
            {
                var ruta = ConfigurationManager.AppSettings["ClientSettingsProvider.ServiceUri"];
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    expReportList = ExpReportDAO.GetPendentsExpReportToSAP(company.Id);
                    if (expReportList == null || expReportList.Count <= 0) continue;

                    using (var cnn = new DIAPIConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw,
                        company.SAPuserDB, company.SAPpassDB, company.DBType, company.SAPdbServer, company.SAPLicenseServer))
                    {
                        ProcessExpenseReportInSAP(cnn, company, expReportList);
                    }
                }
            }
            catch (System.Exception ex)
            {
                var msg = $"[MigrarInformesDeGasto][System.Exception] :: {ex.Message} ";


                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
        }

        private void ProcessExpenseReportInSAP(DIAPIConnection cnn, Company company, List<ExpReport> expReportList)
        {
            string methodName = "MigrarInformesDeGasto/ProcessExpenseReportInSAP";
            User requestUser;
            FundTransac fundTransacReturn;
            Policy policy;
            Fund fund;
            FundRefund fundRefund = null;
            ExpReport expReport;
            ServiceActivity activity = null;

            SAPbobsCOM.Payments oVendorPayments = null;
            SAPbobsCOM.Documents oPurchaseInvoice = null;

            List<Expense> expensesToUpdate = null;
            List<BPartner> bPartnersToUpdate = null;
            List<TpFundTransac> tpFundTransacToCreate = null;
            List<TpFundTransac> tpFundTransacToCreated = null;
            List<FundTransac> fundTransacToCreate;
            List<FundTransac> fundTransacToCreated = null;

            foreach (var r in expReportList)
            {
                expReport = r;
                activity = null;
                fundRefund = null;
                fundTransacToCreate = new List<FundTransac>();
                try
                {
                    // Obtenemos el usuario solicitante , considerando que quien envia (solicita la revisión) el informe, puede ser diferente de quien crea el mismo
                    requestUser = UserDAO.GetUserById(expReport.IdRequestUser);
                    if (requestUser == null)
                    {
                        throw new Exception("[MigrarInformesDeGasto] No se ha identificado al usuario solicitante en el informe de gastos");
                    }
                    policy = PolicyDAO.GetPolicyById(expReport.IdPolicy);
                    if (policy == null)
                    {
                        throw new Exception("[MigrarInformesDeGasto] No se ha identificado la política asociada al informe de gastos");
                    }

                    cnn.oCompany.StartTransaction();

                    if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo)
                    {
                        if (!expReport.IdFund.HasValue)
                        {
                            throw new Exception("[MigrarInformesDeGasto] No se ha identificado un Id de fondo correspondiente al informe de gastos");
                        }

                        fund = FundDAO.GetFundById(expReport.IdFund.Value);
                        if (fund == null)
                        {
                            throw new Exception("[MigrarInformesDeGasto] No se ha identificado el fondo con Id " + expReport.IdFund.Value + " correspondiente al informe de gastos");
                        }

                        if (!fund.IsFlexible && expReport.ReportTotal > fund.Balance)
                        {
                            throw new Exception($"[MigrarInformesDeGasto] El fondo {fund.FundCode} no cuenta con el monto disponible necesario para rendir el informe {expReport.ReportNbr}.");
                        }

                        // Creamos un pago recibido / cuenta por pagar en caso corresponda utilizando el servicio correspondiente (FundMService).
                        if ((expReport.TransAmnt + expReport.FCTransAmnt) > 0)
                        {
                            if ((expReport.TransRate ?? 0) == 0 & company.MainCurrency != expReport.TransCurr)
                            {
                                throw new Exception("[MigrarInformesDeGasto] No se ha especificado la tasa de cambio relacionado a la transacción del reembolso en moneda extranjera.");
                            }

                            if (fund.IsAutoBlock) //IsFlexible
                            {
                                // Creamos un objeto transacción por el concepto de la devolución o "vuelto"
                                fundTransacReturn = new FundTransac()
                                {
                                    IdCompany = expReport.IdCompany,
                                    IdFund = expReport.IdFund.Value,
                                    AccountCode = expReport.AccountCode, // Debe ser un Banco en caso de devolución
                                    TransDate = expReport.TransDate.Date,
                                    TransAccDate = expReport.TransDate.Date,
                                    TransCurr = expReport.TransCurr,
                                    TransRate = expReport.TransRate,
                                    PaymentMethod = expReport.PaymentMethod,
                                    OperationCode = expReport.OperationCode,
                                    TransAmnt = expReport.TransAmnt,
                                    FCTransAmnt = expReport.FCTransAmnt,
                                    IntegrationDate = DateTime.Now,
                                    IdCreaUser = 0,
                                    IdExpReport = expReport.Id,
                                    Comment = expReport.Comment //Comentario para Pago Recibido - Devolución diferencia de Fondo
                                };

                                // Dependiendo del importe del reporte y el importe del fondo, determinamos si es un vuelto una devolución (por exceso) 
                                if (expReport.RepTtlApprvd <= fund.Balance)
                                {
                                    fundTransacReturn.TransType = (int)FundTransTypeEnum.Cargo;
                                    fundTransacReturn.TransSubType = (int)FundTransSubTypeEnum.Devolución;
                                    fundTransacReturn.Debit = 0;
                                    fundTransacReturn.Credit = expReport.TransAmnt;
                                    fundTransacReturn.FCDebit = 0;
                                    fundTransacReturn.FCCredit = expReport.FCTransAmnt;
                                }
                                else
                                {
                                    fundTransacReturn.TransType = (int)FundTransTypeEnum.Abono;
                                    fundTransacReturn.TransSubType = (int)FundTransSubTypeEnum.Rendición;
                                    fundTransacReturn.Debit = expReport.TransAmnt;
                                    fundTransacReturn.Credit = 0;
                                    fundTransacReturn.FCDebit = expReport.FCTransAmnt;
                                    fundTransacReturn.FCCredit = 0;
                                }

                                fundTransacToCreate.Add(fundTransacReturn);
                            }
                        }

                        expReport.IsIntegrated = true;
                        expReport.IntegrationDate = DateTime.Now;

                        // procesa solo los gastos del reporte de gasto
                        // para cada gasto => una factura de compra en SAP
                        // si el documento en SAP se registra bien, genera un FundTransac (pendiente de migrar) y lo agregar a la lista fundTransacToCreate
                        // aún no se registra el fundTransac en la bd SQL
                        // Procesamos los gastos de la rendición de fondos:
                        MigrateApprovedExpensesToSAP(cnn, company, expReport, policy, requestUser, out expensesToUpdate, out bPartnersToUpdate
                            , out tpFundTransacToCreate, ref fundTransacToCreate, out bool bSucess);

                        if (!bSucess)
                        {
                            if (cnn.oCompany.InTransaction)
                                cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                            continue;
                        }
                        else
                        {
                            if (fund.IsAutoDep)
                            {
                                fundRefund = new FundRefund();
                                fundRefund.IdCompany = fund.IdCompany;
                                fundRefund.IdFund = fund.Id;
                                fundRefund.FndRfndName = ("LIQ. AUTOMÁTICA: " + fund.FundCode).GetStringBySize(50);
                                fundRefund.AcctCode = company.ActPaymntAssess ? fund.AccountCode : expReport.AccountCode;
                                fundRefund.Currency = company.ActPaymntAssess ? fund.FundCurr : expReport.TransCurr;
                                fundRefund.ExchRate = expReport.TransRate;
                                fundRefund.PaymentMethod = expReport.PaymentMethod;
                                fundRefund.OperationCode = expReport.OperationCode;
                                fundRefund.FndRfndAt = company.ActPaymntAssess ? DateTime.Today : expReport.TransDate.Date;
                                fundRefund.Comments = company.ActPaymntAssess ? ($"LIQUIDACIÓN AUTOMÁTICA DE LA CAJA CHICA CÓDIGO {fund.FundCode} - NOMBRE \"{fund.FundName}\"").GetStringBySize(255) : expReport.Comment.GetStringBySize(255);
                                fundRefund.Status = (int)FundRefundStatusEnum.Borrador;
                                /* EL CÁLCULO EN LA SIGUIENTE LÍNEA YA SE CALCULA EN EL TRIGER DEL GASTO */
                                //fundRefund.RefundTotal = fund.FundCurr == company.MainCurrency ? fundTransacToCreate.Sum(x => x.TransAmnt) : fundTransacToCreate.Sum(x => x.FCTransAmnt);
                                fundRefund.IsDeleted = false;
                                fundRefund.StatusSAP = (int)FundRefundStatusSAPEnum.Migrado;
                                //string postData = new JavaScriptSerializer().Serialize(fundRefund);
                                //fundRefund = FundRefundDAO.CreateFundRefund(fundRefund);
                                ResponseModel<ResponseDTO> IdFund = FundRefundDAO.CreateFundRefund(fundRefund);
                                fundRefund.Id = IdFund.Entity.Id;
                                expensesToUpdate = expensesToUpdate.Select(e => { e.IdFundRefund = fundRefund.Id; return e; }).ToList();
                            }
                        }
                    }
                    else if (expReport.Type == (int)ExpReportTypeEnums.Reembolso_de_gastos) // Es Reembolso de gastos -> Registrar pago efectuado o cuenta por pagar según corresponda ()
                    {
                        if ((expReport.TransAmnt + expReport.FCTransAmnt) > 0)
                        {
                            bool IsFC = (expReport.TransCurr != company.MainCurrency);

                            if ((expReport.TransRate ?? 0) == 0 & IsFC)
                            {
                                throw new Exception("[MigrarInformesDeGasto] No se ha especificado la tasa de cambio relacionado a la transacción del reembolso en moneda extranjera.");
                            }

                            if (company.ActPaymntAssess)
                            {
                                bool bChangeDocDate = ChangeDateOfDocument(cnn, company, expReport.TransDate);

                                if (bChangeDocDate)
                                {
                                    throw new System.Exception($"Período Contable ({expReport.TransDate.ToString("MMMM")}) cerrado, actualice las fechas de contabilización de los gastos a migrar al SAP.");
                                }

                                oPurchaseInvoice = (SAPbobsCOM.Documents)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseInvoices);

                                if (company.DefDocSeries2.HasValue) oPurchaseInvoice.Series = company.DefDocSeries2.Value;
                                oPurchaseInvoice.CardCode = requestUser.EmployCod;
                                //Serie y correlativo de la solicitud en los campos del sistema y de usuario (localizacion)
                                oPurchaseInvoice.FolioPrefixString = GetFolioPrefFromString(expReport.ReportNbr);
                                oPurchaseInvoice.FolioNumber = GetFolioNumFromString(expReport.ReportNbr);
                                if (company.IsMSSLocalization)
                                {
                                    oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FPC").Value = GetFolioPrefFromString(expReport.ReportNbr);
                                    oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FNC").Value = GetFolioNumFromString(expReport.ReportNbr).ToString();
                                }

                                oPurchaseInvoice.HandWritten = SAPbobsCOM.BoYesNoEnum.tNO;
                                oPurchaseInvoice.DocDate = bChangeDocDate ? DateTime.Today : expReport.TransDate;
                                oPurchaseInvoice.DocDueDate = bChangeDocDate ? DateTime.Today : expReport.TransDate;
                                oPurchaseInvoice.TaxDate = bChangeDocDate ? DateTime.Today : expReport.TransDate;
                                oPurchaseInvoice.DocCurrency = expReport.TransCurr;
                                oPurchaseInvoice.DocType = SAPbobsCOM.BoDocumentTypes.dDocument_Service;
                                if ((expReport.TransRate ?? 0) != 0) oPurchaseInvoice.DocRate = Convert.ToDouble(expReport.TransRate.Value);
                                oPurchaseInvoice.DocTotal = Convert.ToDouble(expReport.SCTransAmnt);
                                oPurchaseInvoice.DocTotalFc = Convert.ToDouble(IsFC ? expReport.FCTransAmnt : 0);
                                oPurchaseInvoice.ControlAccount = policy.AcctCode ?? (IsFC ? company.DefAccount6 : company.DefAccount5);
                                oPurchaseInvoice.Reference2 = requestUser.EmployCod.GetStringBySize(11);
                                oPurchaseInvoice.Comments = (expReport.Comments ?? expReport.Comment).GetStringBySize(254);
                                //oPurchaseInvoice.JournalMemo = expReport.Comments.GetStringBySize(50);
                                oPurchaseInvoice.JournalMemo = (expReport.Comment ?? expReport.Title).GetStringBySize(50);
                                oPurchaseInvoice.Indicator = "DI";

                                //CAMPOS DE USUARIO DE LA LOCALIZACIÓN
                                if (company.IsMSSLocalization)
                                {
                                    oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TOP").Value = "99";
                                    oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TBI").Value = "C";
                                    oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_CBS").Value = "5";
                                }

                                //CAMPOS DE USUARIO DEL SICER
                                oPurchaseInvoice.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                                //oPurchaseInvoice.UserFields.Fields.Item("U_SCR_ADJ").Value = GetExpenseFileRute(company.Id, expReport.Id);  // RUTA DEL ARCHIVO ADJUNTO
                                oPurchaseInvoice.UserFields.Fields.Item("U_SCR_TOS").Value = "7";
                                oPurchaseInvoice.UserFields.Fields.Item("U_SCR_COS").Value = expReport.ReportNbr ?? expReport.Id.ToString();
                                oPurchaseInvoice.UserFields.Fields.Item("U_SCR_COT").Value = expReport.Id.ToString();
                                oPurchaseInvoice.UserFields.Fields.Item("U_SCR_DTS").Value = "03";  // 01 Fondos, 02 Gastos, 03 Informe de gastos
                                oPurchaseInvoice.UserFields.Fields.Item("U_SCR_COP").Value = expReport.ReportNbr; //[SICER] Código ope. padre
                                oPurchaseInvoice.UserFields.Fields.Item("U_SCR_URN").Value = GetUserName(expReport.IdCreaUser); //[SICER] Usuario rendidor
                                oPurchaseInvoice.UserFields.Fields.Item("U_SCR_MGD").Value = "N";

                                oPurchaseInvoice.Lines.Currency = expReport.TransCurr;
                                if ((expReport.TransRate ?? 0) != 0) oPurchaseInvoice.Lines.Rate = Convert.ToDouble(expReport.TransRate.Value);
                                oPurchaseInvoice.Lines.TaxCode = company.DefTaxCode;
                                oPurchaseInvoice.Lines.LineTotal = Convert.ToDouble(expReport.SCTransAmnt);
                                oPurchaseInvoice.Lines.RowTotalFC = Convert.ToDouble(IsFC ? expReport.FCTransAmnt : 0);
                                oPurchaseInvoice.Lines.AccountCode = policy.BridgeAccount ?? company.DefTempAccount;
                                oPurchaseInvoice.Lines.ItemDescription = expReport.Type.GetEnumName(typeof(ExpReportTypeEnums), EnumStringFormat.ToUpper);

                                var xsm = oPurchaseInvoice.GetAsXML();

                                if (oPurchaseInvoice.Add() != 0)
                                {
                                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                                    errorMessage = $"DI API ERROR (oPurchaseInvoice) :: Informe código {expReport.ReportNbr} :: [{errorCode}] {errorMessage}";
                                    activity = new ServiceActivity()
                                    {
                                        IdCompany = company.Id,
                                        ActivityType = (int)ActivityTypeEnum.Error,
                                        ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                                        ObjectSubType = (int)ExpReportTypeEnums.Reembolso_de_gastos,
                                        ObjectID = expReport.Id,
                                        ActivityCode = errorCode.ToString(),
                                        ActivityMessage = errorMessage
                                    };

                                    throw new System.Exception(errorMessage);
                                }
                                else
                                {
                                    //oPurchaseInvoice.GetByKey(int.Parse(cnn.oCompany.GetNewObjectKey()));
                                    var newDocEntry = cnn.oCompany.GetNewObjectKey();

                                    expReport.IntegrationCode = newDocEntry;
                                    expReport.IntegrationType = (int)ExpReportIntegrationTypeEnum.Factura_de_proveedor;
                                }
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(expReport.PaymentDocEntry)) // Para controlar que no se vuelva a generar el pago efectuado por algun error en la clase PerformPostTransactionOperations
                                {
                                    //GENERAMOS EL PAGO EFECTUADO AL TRABAJADOR POR EL REEMBOLSO, LUEGO CANCELAMOS SU DEUDA CON UN PAGO RECIBIDO DESDE LA CUENTA TRANSITORIA
                                    oVendorPayments = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);
                                    oVendorPayments.CardCode = requestUser.EmployCod;
                                    oVendorPayments.DocType = SAPbobsCOM.BoRcptTypes.rSupplier; // "rSupplier";           
                                    //Fecha de Devolución debe ser el día en que se informa - revisar caso para cajas chicas
                                    oVendorPayments.DocDate = expReport.TransDate.Date;
                                    oVendorPayments.TaxDate = expReport.TransDate.Date;
                                    oVendorPayments.DueDate = expReport.TransDate.Date;

                                    switch ((ExpReportPaymentMethodEnum)expReport.PaymentMethod)
                                    {
                                        case ExpReportPaymentMethodEnum.Transferencia:
                                            oVendorPayments.TransferAccount = expReport.AccountCode;
                                            oVendorPayments.TransferDate = expReport.TransDate;
                                            oVendorPayments.TransferReference = expReport.OperationCode;
                                            oVendorPayments.TransferSum = Convert.ToDouble(IsFC ? expReport.FCTransAmnt : expReport.SCTransAmnt);
                                            break;
                                        case ExpReportPaymentMethodEnum.Ninguno:
                                        case ExpReportPaymentMethodEnum.Efectivo:
                                        //case ExpReportPaymentMethodEnum.Cheque: //Medio de pago Cheque pendiente
                                        default:
                                            oVendorPayments.CashAccount = expReport.AccountCode;
                                            oVendorPayments.CashSum = Convert.ToDouble(IsFC ? expReport.FCTransAmnt : expReport.SCTransAmnt);
                                            break;
                                    }

                                    oVendorPayments.DocCurrency = expReport.TransCurr;
                                    oVendorPayments.DocRate = Convert.ToDouble(IsFC ? (expReport.TransRate.HasValue ? 0 : expReport.TransRate.Value) : 0);
                                    oVendorPayments.Remarks = (expReport.Comments ?? expReport.Comment).GetStringBySize(254);
                                    oVendorPayments.JournalRemarks = (expReport.Comment ?? expReport.Title).GetStringBySize(50);
                                    oVendorPayments.ControlAccount = policy.AcctCode ?? (IsFC ? company.DefAccount6 : company.DefAccount5);

                                    #region Campos de usuario
                                    oVendorPayments.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                                    oVendorPayments.UserFields.Fields.Item("U_SCR_COS").Value = expReport.ReportNbr ?? expReport.Id.ToString();
                                    oVendorPayments.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                                    oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = "7"; // Reembolso de gasto
                                    #endregion

                                    #region Campos de usuario - Localización
                                    if (company.IsMSSLocalization)
                                    {
                                        switch ((FundTransPaymentMethodEnum)expReport.PaymentMethod)
                                        {
                                            case FundTransPaymentMethodEnum.Ninguno:
                                            case FundTransPaymentMethodEnum.Efectivo:
                                                oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                                                break;
                                            case FundTransPaymentMethodEnum.Transferencia:
                                                oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "003";
                                                break;
                                        }
                                    }
                                    #endregion
                                    //var jsonVenderPayments = JsonConvert.SerializeObject(oVendorPayments);

                                    if (oVendorPayments.Add() != 0)
                                    {
                                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                                        errorMessage = $"DI API ERROR (oVendorPayments) :: Informe código {expReport.ReportNbr} :: [{errorCode}] {errorMessage}";

                                        activity = new ServiceActivity()
                                        {
                                            IdCompany = company.Id,
                                            ActivityType = (int)ActivityTypeEnum.Error,
                                            ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                                            ObjectSubType = (int)ExpReportTypeEnums.Reembolso_de_gastos,
                                            ObjectID = expReport.Id,
                                            ActivityCode = errorCode.ToString(),
                                            ActivityMessage = errorMessage
                                        };

                                        throw new System.Exception(errorMessage);
                                    }
                                    else
                                    {
                                        //Lo comentamos para poder colocar en su lugar la info del pago recibido que se genera a continuación: 
                                        //var docEntry = cnn.oCompany.GetNewObjectKey();
                                        //expReport.IntegrationCode = docEntry;
                                        //expReport.IntegrationType = (int)ExpReportIntegrationTypeEnum.Pago_efectuado; 
                                        expReport.PaymentDocEntry = cnn.oCompany.GetNewObjectKey();
                                    }
                                }
                            }
                        }
                        else
                        {
                            throw new Exception("No se ha especificado el importe total de la transacción por el reembolso de gastos.");
                        }

                        expReport.IsIntegrated = true;
                        expReport.IntegrationDate = DateTime.Now;

                        // Procesamos los gastos del reembolso de gastos:
                        MigrateApprovedExpensesToSAP(cnn, company, expReport, policy, requestUser, out expensesToUpdate, out bPartnersToUpdate
                            , out tpFundTransacToCreate, ref fundTransacToCreate, out bool bSucess);

                        if (!bSucess)
                        {
                            if (cnn.oCompany.InTransaction)
                                cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                            continue;
                        }
                    }
                    else
                    {
                        throw new Exception("[MigrarInformesDeGasto] Tipo de informe de gastos no implementado.");
                    }
                    try
                    {
                        // crea los objetos recolectados en los procesos
                        // aquí se registran a nivel de BD SQL con el backend web api 
                        MigrateObjectsToSICER(
                            expensesToUpdate,
                            bPartnersToUpdate,
                            tpFundTransacToCreate,
                            out tpFundTransacToCreated,
                            fundTransacToCreate,
                            out fundTransacToCreated,
                            ref expReport);

                        if (fundRefund != null)
                        {
                            fundRefund.IdUpdUser = 0;
                            //var postData = new JavaScriptSerializer().Serialize(fundRefund);
                            FundRefundDAO.Execute(fundRefund);
                        }

                        var json = expReport.ToJson();

                        //Finalmente actualizamos el informe de gastos:
                        ExpReportDAO.UpdateExpReport(expReport);
                    }
                    catch (WebException we)
                    {
                        Logger.LoggerInstance().LogError(we, methodName, string.Empty, Environment.MachineName, string.Empty);
                        var msg = string.Empty;
                        SvrException error = null;
                        if (we.Response != null)
                        {
                            HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                            StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                            error = new JavaScriptSerializer().Deserialize<SvrException>(reader.ReadToEnd());
                        }

                        if (error != null)
                        {
                            msg = $"[{error.Capa}.Exception] {error.Descripcion}. ";
                        }
                        else if (we?.Message != null)
                        {
                            msg = we.Message;
                        }
                        else
                        {
                            msg = "Error desconocido mientras se migraban los objetos a SICER. ";
                        }

                        throw new Exception(msg);
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }

                    if (cnn.oCompany.InTransaction)
                        cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                    PerformPostTransactionOperations(cnn, company, requestUser, expReport, policy);
                }
                catch (Exception ex)
                {
                    if (cnn.oCompany.InTransaction)
                        cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                    var msg = $"[MigrarInformesDeGasto] Informe N° {expReport.ReportNbr} [Id#{expReport.Id}] no procesado :: {ex.Message} ";

                    if (activity == null)
                    {
                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                            ObjectSubType = -1,
                            ObjectID = expReport.Id,
                            ActivityCode = "-9999",
                            ActivityMessage = msg
                        };
                    }


                    Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                        Environment.MachineName, string.Empty);

                    ExecuteRollBack(expensesToUpdate, bPartnersToUpdate, tpFundTransacToCreated, fundTransacToCreated, expReport, fundRefund);
                }
                finally
                {
                    //if (activity != null) ActivityDAO.CreateActivity(activity);
                    if (activity != null)
                    {
                        var rpt = ActivityDAO.CreateActivity(activity);
                        //Se ha agregadp rpt.Entity.Id, antes rpt.Id
                        activity.Id = rpt.Entity.Id;

                        if (activity.ObjectType == (int)ActivityObjectTypeEnum.Gasto)
                        {
                            var rsultado = ActivityDAO.UpdateServiceActivity(activity);
                        }
                    }
                    cnn.ReleaseComObject(oVendorPayments);
                    oVendorPayments = null;
                    cnn.ReleaseComObject(oPurchaseInvoice);
                    oPurchaseInvoice = null;
                }
            }
        }

        private void MigrateApprovedExpensesToSAP(DIAPIConnection cnn, Company company, ExpReport expReport, Policy policy, User requestUser
            , out List<Expense> expensesToUpdate, out List<BPartner> bPartnersToUpdate, out List<TpFundTransac> tpFundTransacToCreate
            , ref List<FundTransac> fundTransacToCreate, out bool bSucess)
        {
            bSucess = true;
            Fund fund = null;
            Expense expense;
            expensesToUpdate = new List<Expense>();
            bPartnersToUpdate = new List<BPartner>();
            tpFundTransacToCreate = new List<TpFundTransac>();

            string sFundAccount = string.Empty
                , sFundCurrency = string.Empty;

            // Obtenemos SOLO los gastos aprobados del informe de gastos
            var expenses = ExpenseDAO.GetPendentsExpenseToSAP(company.Id, expReport.Id).OrderBy(x => x.Id).ToList();
            var seriesDocTypes = SeriesDocTypeDAO.GetSeriesDocTypes(id: null, idPolicy: expReport.IdPolicy, docSubType: null);

            if (expReport.IdFund.HasValue)
            {
                fund = FundDAO.GetFundById(expReport.IdFund.Value);
                sFundAccount = fund.AccountCode;
                sFundCurrency = fund.FundCurr;
            }
            else
            {
                bool IsFC = (expReport.TransCurr != company.MainCurrency);

                sFundAccount = policy.AcctCode ?? (IsFC ? company.DefAccount6 : company.DefAccount5);
                sFundCurrency = policy.Currency;
            }

            foreach (var e in expenses)
            {
                expense = e;

                expense.Category = expense.Category ?? CategoryDAO.GetCategoryById(expense.IdCategory);
                expense.BPartner = expense.BPartner ?? (expense.IdBPartner.HasValue ? BPartnerDAO.GetBPartnerById(expense.IdBPartner.Value) : null); // A estas alturas del proceso, el SN ya debería estar creado en la BD de SICER

                switch ((ExpenseDocSubTypeEnum)expense.DocSubType)
                {
                    case ExpenseDocSubTypeEnum.Registro_de_compras:
                        GenerateExpenseDocSubType1(
                            cnn,
                            company,
                            expReport,
                            ref expensesToUpdate,
                            ref fundTransacToCreate,
                            ref bPartnersToUpdate,
                            fund,
                            policy,
                            expense,
                            seriesDocTypes,
                            ref bSucess); break;
                    case ExpenseDocSubTypeEnum.Gasto_directo:
                        GenerateExpenseDocSubType2(
                            cnn,
                            company,
                            expReport,
                            ref expensesToUpdate,
                            ref fundTransacToCreate,
                            fund,
                            policy,
                            expense,
                            seriesDocTypes,
                            ref bSucess); break;
                    case ExpenseDocSubTypeEnum.Reembolso_a_cliente:
                        GenerateExpenseDocSubType3(
                            cnn,
                            company,
                            expReport,
                            ref expensesToUpdate,
                            ref tpFundTransacToCreate,
                            ref fundTransacToCreate,
                            fund,
                            policy,
                            expense,
                            sFundAccount,
                            seriesDocTypes,
                            ref bSucess); break;
                    default:
                        throw new System.Exception("Subtipo de gasto no implementado.");
                }

                if (bSucess == false) return;
            }
        }

        private void GenerateExpenseDocSubType1(DIAPIConnection cnn,
                                                Company company,
                                                ExpReport expReport,
                                                ref List<Expense> expensesToUpdate,
                                                ref List<FundTransac> fundTransacToCreate,
                                                ref List<BPartner> bPartnersToUpdate,
                                                Fund fund,
                                                Policy policy,
                                                Expense expense,
                                                List<SeriesDocType> seriesDocTypes,
                                                ref bool bSucess)
        {
            string sDocSerie, sExpenseAccount;
            bool /*IsDiferentCurrency = false, */IsForeingCurrency = false;
            int iFolioNum;
            FundTransac fundTransac;
            ServiceActivity activity = null;

            SAPbobsCOM.Documents oPurchaseInvoice = null;
            SAPbobsCOM.Recordset oRecordset = null;
            SAPbobsCOM.Payments oVendorPayments = null;

            bool bChangeDocDate;
            try
            {
                #region Registro_de_compras

                IsForeingCurrency = expense.Currency != company.MainCurrency;

                // A estas alturas del proceso, el SN ya debería estar creado en la BD de SICER. El siguiente método es solo una salva.
                if (!expense.BPartner.IsIntegrated)
                {
                    expense.BPartner = CreateBusinessPartnerInSAP(company, expense.BPartner, cnn, ref activity, expense.RetCode);
                    bPartnersToUpdate.Add(expense.BPartner);
                }
                //} else if (!string.IsNullOrEmpty(expense.RetCode))
                //{
                //    expense.BPartner = UpdateBusinessPartnerInSAP(company, expense.BPartner, cnn, ref activity, expense.RetCode);
                //}

                oPurchaseInvoice = (SAPbobsCOM.Documents)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oPurchaseInvoices);

                sExpenseAccount = string.IsNullOrEmpty(expense.ExpenseAccount) ? expense.Category.AcctCode : expense.ExpenseAccount; // --> Debe ser "No asociada"

                var purchaseInvoice = new PurchaseInvoiceXS().SearchPurchaseInvoice(company.SAPdbName, expense.BPartner.CardCode, expense.FolioPref, expense.FolioNum);

                bool isSuccess = false;

                if (purchaseInvoice != -1)
                {
                    //Obtenemos la Factura
                    oPurchaseInvoice.GetByKey(purchaseInvoice);

                    //Validamos si la factura fue creada por SICER
                    if ((string)oPurchaseInvoice.UserFields.Fields.Item("U_MSS_ORPT").Value == "S")
                    {
                        isSuccess = true;
                    }
                    else //De lo contrario, indicamos un error
                    {
                        throw new System.Exception($"La factura {expense.FolioPref}-{expense.FolioNum} del proveedor {expense.BPartner.CardCode} ya existe en SAP.");
                    }
                }
                else
                {
                    if (company.ActElectReceivers) // flag que habilita esta característica para ciertos clientes (véase el diccionario de datos)
                    {
                        //Comprobamos si el comprobante ya existe en SAP como factura de proveedor o como un borrador
                        oRecordset = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        oRecordset.DoQuery(Queries.GetSearchPurchaseInvoiceQuery(cnn.oCompany.DbServerType, expense.BPartner.CardCode, expense.FolioPref.GetStringBySize(4), expense.FolioNum));

                        if (oRecordset.RecordCount > 0)
                        {
                            if (oRecordset.Fields.Item("IsDraf").Value.ToString() == "Y")
                            {
                                throw new System.Exception("El documento factura de proveedor correspondiente al gasto con ID " + expense.Id + " se encuentra en SAP en estado borrador" +
                                    ", por lo tanto la rendición no podrá ser procesada hasta que ese gasto sea contabilizado.");
                            }
                            else
                            {
                                var temo = oRecordset.Fields.Item("DocEntry").Value.ToString();
                                oPurchaseInvoice.GetByKey(int.Parse(oRecordset.Fields.Item("DocEntry").Value.ToString()));

                                expense.IsIntegrated = true;
                                expense.IntegrationDate = DateTime.Now;
                                expense.IntegrationCode = oPurchaseInvoice.DocEntry.ToString();/*oPurchaseInvoice.DocEntry.ToString();*/
                                expense.IntegrationType = (int)ExpenseIntegrationTypeEnum.Factura_de_proveedor;

                                if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo && expReport.IdFund.HasValue)
                                {
                                    // Creamos el asiento que aplica al fondo (caja chica, entrega a rendir, vale provisional)
                                    fundTransac = new FundTransac()
                                    {
                                        IdCompany = expReport.IdCompany,
                                        IdFund = expReport.IdFund.Value,
                                        AccountCode = sExpenseAccount,
                                        TransCurr = expense.Currency,
                                        TransDate = expense.DocDate,
                                        TransAccDate = expense.DocAccDate.HasValue ? expense.DocAccDate.Value : expReport.CloseDate.Value,
                                        TransRate = expense.ExchRateSC,
                                        TransType = (int)FundTransTypeEnum.Cargo,
                                        TransSubType = (int)FundTransSubTypeEnum.Rendición,
                                        PaymentMethod = (int)FundTransPaymentMethodEnum.Efectivo,
                                        OperationCode = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum),
                                        Comment = expense.Comments,
                                        IdExpense = expense.Id,
                                        IdExpReport = expReport.Id,
                                        IsIntegrated = false,
                                        IsDeleted = false,
                                        CreatedAt = DateTime.Now,
                                        IdCreaUser = 0,
                                        Debit = 0,
                                        FCDebit = 0,
                                        StatusSAP = (int)FundRefundStatusSAPEnum.Migrado
                                    };

                                    if (!string.IsNullOrEmpty(expense.RetCode))
                                    {
                                        expense.RetAmount = Convert.ToDecimal(oPurchaseInvoice.WithholdingTaxData.WTAmount);
                                        expense.RetAmountFC = Convert.ToDecimal(oPurchaseInvoice.WithholdingTaxData.WTAmountFC);
                                    }

                                    fundTransac.Credit = expense.SumApplied;
                                    fundTransac.FCCredit = expense.AppliedFC;
                                    fundTransac.TransAmnt = expense.SumApplied;
                                    fundTransac.FCTransAmnt = expense.AppliedFC;

                                    fundTransacToCreate.Add(fundTransac);
                                }
                                if (expReport.Type == (int)ExpReportTypeEnums.Reembolso_de_gastos)
                                {
                                    // Cancelamos la factura de proveedor con la cuenta transitoria
                                    oVendorPayments = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);

                                    oVendorPayments.CardCode = oPurchaseInvoice.CardCode;
                                    oVendorPayments.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;
                                    oVendorPayments.DocDate = oPurchaseInvoice.DocDate;
                                    oVendorPayments.DueDate = oPurchaseInvoice.DocDueDate;
                                    oVendorPayments.TaxDate = oPurchaseInvoice.TaxDate;
                                    oVendorPayments.DocCurrency = oPurchaseInvoice.DocCurrency;
                                    if (IsForeingCurrency) oVendorPayments.DocRate = Convert.ToDouble(expense.ExchRateSC);
                                    oVendorPayments.CashAccount = policy.BridgeAccount ?? company.DefTempAccount;
                                    oVendorPayments.CashSum = Convert.ToDouble(IsForeingCurrency ? expense.AppliedFC : expense.AppliedSC);
                                    oVendorPayments.Remarks = oPurchaseInvoice.Comments;
                                    oVendorPayments.JournalRemarks = oPurchaseInvoice.JournalMemo;

                                    #region Campos de usuario
                                    oVendorPayments.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                                    oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = "8";
                                    oVendorPayments.UserFields.Fields.Item("U_SCR_COS").Value = string.Format("{0}-{1}", oPurchaseInvoice.FolioPrefixString, oPurchaseInvoice.FolioNumber);
                                    oVendorPayments.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                                    #endregion
                                    #region Campos de usuario - Localización
                                    if (company.IsMSSLocalization)
                                    {
                                        oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                                    }
                                    #endregion

                                    oVendorPayments.Invoices.DocEntry = oPurchaseInvoice.DocEntry;
                                    oVendorPayments.Invoices.InvoiceType = SAPbobsCOM.BoRcptInvTypes.it_PurchaseInvoice;
                                    oVendorPayments.Invoices.DiscountPercent = 0;
                                    oVendorPayments.Invoices.SumApplied = Convert.ToDouble(expense.AppliedSC);
                                    oVendorPayments.Invoices.AppliedFC = Convert.ToDouble(IsForeingCurrency ? expense.AppliedFC : 0);

                                    var result = oVendorPayments.GetAsXML();

                                    if (oVendorPayments.Add() != 0)
                                    {
                                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                                        errorMessage = $"DI API ERROR (oVendorPayments) :: Gasto folio N° {expense.FolioPref}-{expense.FolioNum} :: [{errorCode}] {errorMessage}";
                                        activity = new ServiceActivity()
                                        {
                                            IdCompany = company.Id,
                                            ActivityType = (int)ActivityTypeEnum.Error,
                                            ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                                            ObjectSubType = (int)ExpenseDocSubTypeEnum.Registro_de_compras,
                                            ObjectID = expense.Id,
                                            ActivityCode = errorCode.ToString(),
                                            ActivityMessage = errorMessage
                                        };

                                        throw new System.Exception(errorMessage);
                                    }
                                    else
                                    {
                                        expense.PaymentDocEntry = cnn.oCompany.GetNewObjectKey();
                                        if (!expense.DocAccDate.HasValue)
                                        {
                                            expense.DocAccDate = expReport.CloseDate;
                                        }
                                    }
                                }

                                expensesToUpdate.Add(expense);

                                return;
                            }
                        }
                    }

                    sDocSerie = (from sdt in seriesDocTypes
                                 where sdt.DocType == expense.DocType
                                 && sdt.DocSubType == expense.DocSubType
                                 select sdt.DocSerie).FirstOrDefault();

                    //Mejora Nº6 Para Período Contable Bloqueado o Cerrando Período se mantiene la fecha de documento registrada
                    //bChangeDocDate = ChangeDateOfDocument(cnn, company, expense.DocDate);
                    DateTime dateToCheck = expense.DocAccDate.HasValue ? expense.DocAccDate.Value : expReport.CloseDate.Value;
                    bChangeDocDate = ChangeDateOfDocument(cnn, company, dateToCheck);
                    //bChangeDocDate = ChangeDateOfDocument(cnn, company, expense.CreatedAt);

                    if (bChangeDocDate)
                    {
                        throw new System.Exception($"Período Contable ({dateToCheck.ToString("MMMM")}) cerrado, actualice las fechas de contabilización de los gastos a migrar al SAP.");
                    }

                    if (!string.IsNullOrEmpty(sDocSerie)) oPurchaseInvoice.Series = int.Parse(sDocSerie);
                    oPurchaseInvoice.CardCode = expense.BPartner.CardCode;
                    oPurchaseInvoice.HandWritten = SAPbobsCOM.BoYesNoEnum.tNO;
                    oPurchaseInvoice.NumAtCard = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum).GetStringBySize(100);

                    //Mejora Nº6 Habilitar campo Fecha de Contabilización
                    oPurchaseInvoice.DocDate = expense.DocAccDate.HasValue ? expense.DocAccDate.Value : expReport.CloseDate.Value; // Fecha de contabilización
                                                                                                                                   //oPurchaseInvoice.DocDate = bChangeDocDate ? DateTime.Today : expense.DocAccDate; // Fecha de contabilización
                                                                                                                                   //oPurchaseInvoice.DocDate = bChangeDocDate ? DateTime.Today : expense.CreatedAt; // Fecha de contabilización

                    oPurchaseInvoice.DocDueDate = expense.DocAccDate.HasValue ? expense.DocAccDate.Value : expReport.CloseDate.Value; // Fecha de vencimiento
                                                                                                                                      //oPurchaseInvoice.DocDueDate = bChangeDocDate ? DateTime.Today : expense.DocAccDate; // -> Fecha de vencimiento
                                                                                                                                      //oPurchaseInvoice.DocDueDate = bChangeDocDate ? DateTime.Today : expense.CreatedAt; // -> Fecha de vencimiento

                    //Mejora Nº6 Para Período Contable Bloqueado o Cerrando Período se mantiene la fecha de documento registrada
                    //Observación - La fecha del documente debe manternerse sin importar condición del periódo contable
                    oPurchaseInvoice.TaxDate = expense.DocDate; // Fecha de documento
                                                                //oPurchaseInvoice.TaxDate = bChangeDocDate ? DateTime.Today : expense.DocDate; // Fecha de documento
                                                                //oPurchaseInvoice.TaxDate = bChangeDocDate ? DateTime.Today : expense.CreatedAt; // Fecha de documento

                    oPurchaseInvoice.DocCurrency = expense.Currency;

                    if (IsForeingCurrency) oPurchaseInvoice.DocRate = Convert.ToDouble(expense.ExchRateSC);

                    // 05/10/2020: Se agregó las siguientes 3 líneas para que SAP no calcule de forma diferente el importe del total del documento. 
                    oPurchaseInvoice.DocTotal = Convert.ToDouble(expense.DocTotalSC);
                    oPurchaseInvoice.DocTotalFc = Convert.ToDouble(expense.DocTotalFC);
                    oPurchaseInvoice.DiscountPercent = 0.00;
                    // 05/10/2020: Fin de la actualización

                    oPurchaseInvoice.FolioPrefixString = expense.FolioPref.GetStringBySize(4);
                    oPurchaseInvoice.FolioNumber = int.TryParse(expense.FolioNum, out iFolioNum) ? iFolioNum : 0; //Mejora - Permitir alfanumerico
                    oPurchaseInvoice.Comments = expense.Comments.GetStringBySize(254);
                    //oPurchaseInvoice.JournalMemo = expense.Comments;
                    oPurchaseInvoice.JournalMemo = expense.Comments.GetStringBySize(50); //Campo SAP Max 50 Caracteres
                    oPurchaseInvoice.Indicator = expense.DocType;

                    // Validamos la cuenta asociada a usar según contexto:
                    if (expense.DocType == company.DocTypeCodeRH) // Si es un RH
                    {
                        oPurchaseInvoice.ControlAccount = IsForeingCurrency ? company.DefAccount12 : company.DefAccount11;
                    }
                    else // Cualquier otro escenario
                    {
                        oPurchaseInvoice.ControlAccount = IsForeingCurrency ? company.DefAccount4 : company.DefAccount3;
                    }

                    // Campos de usuario (Localización): 
                    if (company.IsMSSLocalization)
                    {
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FPC").Value = expense.FolioPref;
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FNC").Value = expense.FolioNum; //Mejora FolioNum debe permitir alfanumerico
                                                                                                        //oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_FNC").Value = (int.TryParse(expense.FolioNum, out iFolioNum) ? iFolioNum : 0).ToString();

                        //[2022/07/21][RLAZARO2] - MEJORA #43: GASTOS NO DOMICILIADO MIGRAR COMO TIPO DE OPERACIÓN = IMPORTACION (18)
                        if (expense.DocType == "91" || expense.DocType == "97" || expense.DocType == "98")
                        {
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TOP").Value = "18"; // Tipo de operación: "IMPORTACION"
                                                                                                //[2022/07/19][RLAZARO2] - MEJORA #41: REGISTRO DE GASTOS-REGISTRO DE COMPRAS AÑADIR CAMPO PARA SELECCIONAR TIPO DE RENTA NO DOMICILIADO
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TRT").Value = expense.TaxTypeNonResident;
                            //[2022/07/19][RLAZARO2] - MEJORA #42: REGISTRO DE GASTOS-REGISTRO DE COMPRAS AÑADIR CAMPO PARA SELECCIONAR MOD.SERV.PRE. NO DOMICILIADO
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_MSP").Value = expense.ModeServiceProvidedNonResident;
                        }
                        else
                        {
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TOP").Value = "02"; // Tipo de operación: "COMPRA NACIONAL"
                        }

                        //Mejora Nº1 Habilitar campo Tipo de Gasto - Classificación Bienes/Servicios Adq.
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_CBS").Value = expense.ExpType.ToString(); // Clasif. Bienes/Serv. Adquir.: "3 - OTROS ACTIVOS NO CONSIDERANDOS EN LOS NUMERALES 1 Y 2"

                        //Mejora Nº3 Habilitar campo Tipo de Boleto Aéreo
                        if (expense.DocType == "05")
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TBA").Value = expense.AirTicketType.ToString();

                        bool ActPurchProration = GetLocalizationConfig(company, "U_MSSL_PRT"); //Activar prorrateo de compras
                        if (ActPurchProration && company.ActPurchProration)
                        {
                            oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TBI").Value = "B"; // OPERACIÓN MIXTA
                        }
                        else
                        {
                            //[2023/01/05][RLAZARO2] MEJORA #40: REGISTRO DE GASTOS-REGISTRO DE COMPRAS AÑADIR CAMPO PARA SELECCIONAR TIPO DE BASE IMPONIBLE
                            if (string.IsNullOrEmpty(expense.TaxBaseType)) //Si es vacío o nulo, es automático y ToSAP decide
                            {

                                if ((expense.TaxAmount + expense.TaxAmountFC) > 0)
                                {
                                    oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TBI").Value = "A";
                                } // OPERACIÓN GRAVADA 
                                else
                                {
                                    oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TBI").Value = "C";
                                } // OPERACIÓN NO GRAVADA
                                if ((expense.TaxAmount + expense.TaxAmountFC) > 0 &&
                                    ((expense.DocTotalIn ?? 0) + (expense.DocTotalInFC ?? 0) + (expense.OthrTaxAmnt ?? 0) + (expense.OthrTaxAmntFC ?? 0) > 0))
                                {
                                    oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TBI").Value = "B";
                                } // OPERACIÓN MIXTA
                            }
                            else
                            {
                                oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_TBI").Value = expense.TaxBaseType;
                            }
                        }
                    }

                    // Campos de usuario (SICER):
                    oPurchaseInvoice.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    oPurchaseInvoice.UserFields.Fields.Item("U_SCR_ADJ").Value = GetExpenseFileRute(company.Id, expense.Id);  // RUTA DEL ARCHIVO ADJUNTO
                    oPurchaseInvoice.UserFields.Fields.Item("U_SCR_TOS").Value = "8";
                    oPurchaseInvoice.UserFields.Fields.Item("U_SCR_COS").Value = expense.Id.ToString(); //[SICER] Código de operación
                    oPurchaseInvoice.UserFields.Fields.Item("U_SCR_COT").Value = expense.Id.ToString();
                    oPurchaseInvoice.UserFields.Fields.Item("U_SCR_DTS").Value = "02";  // 01 Fondos, 02 Gastos, 03 Informe de gastos
                    oPurchaseInvoice.UserFields.Fields.Item("U_SCR_COP").Value = expReport.ReportNbr; //[SICER] Código ope. padre
                    oPurchaseInvoice.UserFields.Fields.Item("U_SCR_URN").Value = GetUserName(expense.IdCreaUser); //[SICER] Usuario rendidor
                    oPurchaseInvoice.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";

                    //CAMPOS DEL REGISTRO DE COMPRAS POR DEFECTO 10012022 - GALEMAN - TRANSPORTADORA CALLAO
                    //oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TPCP").Value = "69";
                    //oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TACT").Value = "N";

                    if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                    {
                        oPurchaseInvoice.Series = 110;

                        BPartner bPClient = null;
                        TpFund tpFund = null;
                        FundRequest fundReq = null;

                        bPClient = (expReport.IdBPartner.HasValue ? BPartnerDAO.GetBPartnerById(expReport.IdBPartner.Value) : null);

                        if (fund != null && fund.IdFundRequest.HasValue)
                        {
                            fundReq = FundReqDAO.GetFundRequestById(fund.IdFundRequest.Value);
                        }
                        if (fund != null && fund.IdTpFund.HasValue)
                        {
                            tpFund = TpFundDAO.GetTpFundById(fund.IdTpFund.Value);
                        }

                        var expUser = UserDAO.GetUserById(expense.IdCreaUser);
                        var expTraces = ExpTraceDAO.GetExpTraceByIdExp(expense.Id);
                        if (expTraces != null && expTraces.Count == 0) expTraces = null;
                        var expTrace = expTraces == null ? null : (from et in expTraces where et.IdUser != expUser.Id orderby et.Id descending select et).FirstOrDefault();
                        var appUser = expTrace == null ? null : UserDAO.GetUserById(expTrace.IdUser);

                        //oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TPGT").Value = "GE";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TPGT").Value = fund != null && fund.FundType == (int)FundTypeEnum.Vale_provisional ? "GC" : "GE";
                        //if (!string.IsNullOrEmpty(expense.StrUsFldVls_3)) oPurchaseInvoice.UserFields.Fields.Item("U_MSS_GSCL").Value = expense.StrUsFldVls_3;
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_GSCL").Value = "FEST";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_PRFD").Value = tpFund != null ? "Y" : "N";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_NROPF").Value = tpFund != null ? tpFund.TpFundCode : "";

                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_CDSN").Value = bPClient != null ? bPClient.CardCode : "";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_NREQ").Value = fund != null ? (fund.FundCode ?? string.Empty) : string.Empty;
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_NMSN").Value = bPClient != null ? bPClient.CardName : "";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_CDOS").Value = fundReq != null
                            && !string.IsNullOrEmpty(fundReq.OrderCode)
                            && !string.IsNullOrEmpty(fundReq.OrderName) ? string.Concat(fundReq.OrderCode, "-", fundReq.OrderName) : "";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_NROSF").Value = fundReq != null ? fundReq.Code : "";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_FCPF").Value = fundReq != null ? fundReq.CreatedAt.ToString("yyyyMMdd") : "";
                        //oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TDGE").Value = expense.DocType == "DI" ? (expense.StrUsFldVls_4 ?? "") : expense.DocType;
                        if (!string.IsNullOrEmpty(expense.StrUsFldVls_1)) oPurchaseInvoice.UserFields.Fields.Item("U_MSS_TDGE").Value = expense.StrUsFldVls_1;
                        //if (!string.IsNullOrEmpty(expense.StrUsFldVls_7)) oPurchaseInvoice.UserFields.Fields.Item("U_MSS_MNPF").Value = expense.StrUsFldVls_7;
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_MNPF").Value = tpFund != null ? tpFund.FundCurr : string.Empty;
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_ABOR").Value = tpFund != null ? tpFund.EmployName : string.Empty;

                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_SLPU").Value = expUser != null ? expUser.AliasName : "";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_APPU").Value = appUser != null ? appUser.AliasName : "";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSS_ESTREG").Value = "N";

                        //Líneas:
                        //oPurchaseInvoice.Lines.UserFields.Fields.Item("U_MSS_COCE").Value = category.CategCode;
                        if (!string.IsNullOrEmpty(expense.StrUsFldVls_2)) oPurchaseInvoice.Lines.UserFields.Fields.Item("U_MSS_COCE").Value = expense.StrUsFldVls_2;
                    }

                    oPurchaseInvoice.DocType = SAPbobsCOM.BoDocumentTypes.dDocument_Service;
                    oPurchaseInvoice.Lines.AccountCode = sExpenseAccount;
                    oPurchaseInvoice.Lines.ItemDescription = expense.Category.CategName;

                    oPurchaseInvoice.Lines.Currency = expense.Currency;
                    if (IsForeingCurrency) oPurchaseInvoice.Lines.Rate = Convert.ToDouble(expense.ExchRateSC);
                    oPurchaseInvoice.Lines.TaxCode = expense.TaxCode;
                    oPurchaseInvoice.Lines.LineTotal = Convert.ToDouble(expense.NetAmountSC);
                    oPurchaseInvoice.Lines.RowTotalFC = Convert.ToDouble(IsForeingCurrency ? expense.NetAmountFC : 0);
                    oPurchaseInvoice.Lines.CostingCode = expense.CostCntr1;
                    oPurchaseInvoice.Lines.CostingCode2 = expense.CostCntr2;
                    oPurchaseInvoice.Lines.CostingCode3 = expense.CostCntr3;
                    oPurchaseInvoice.Lines.CostingCode4 = expense.CostCntr4;
                    oPurchaseInvoice.Lines.CostingCode5 = expense.CostCntr5;
                    oPurchaseInvoice.Lines.ProjectCode = expense.Project;
                    oPurchaseInvoice.Lines.DiscountPercent = 0.00;

                    if (!string.IsNullOrEmpty(expense.RetCode))
                    {
                        oPurchaseInvoice.WithholdingTaxData.WTCode = expense.RetCode;
                        oPurchaseInvoice.WithholdingTaxData.Add();
                    }

                    if (expense.IsDetraction ?? false)
                    {
                        oPurchaseInvoice.Lines.UserFields.Fields.Item("U_MSSL_CGD").Value = expense.DetGroup;

                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_ADT").Value = "Y";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_AUD").Value = "Y";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_CDT").Value = expense.DetGroup;
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_PDT").Value = Convert.ToDouble(expense.DetPercent ?? 0);
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_MDT").Value = Convert.ToDouble((expense.Currency == company.MainCurrency ? expense.DetAmount : expense.DetAmountFC) ?? 0);

                        if (company.IsMSSLocalization)
                        {
                            var loca = new Localization(cnn.oCompany);
                            if (!loca.ValidateLocalOpe(ref oPurchaseInvoice, true, out string msg))
                            {
                                throw new System.Exception($"LOCALIZACIÓN ERROR (ValidateLocalOpe): {msg}");
                            }
                        }
                    }
                    else
                    {
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_ADT").Value = "N";
                        oPurchaseInvoice.UserFields.Fields.Item("U_MSSL_AUD").Value = "N";
                    }

                    if (((expense.DocTotalIn ?? 0) + (expense.DocTotalInFC ?? 0)) > 0) // Nueva línea para el importe inafecto.
                    {
                        if (string.IsNullOrEmpty(company.DefTaxCode1))
                        {
                            throw new System.Exception("No se ha definido el código de impuesto que se utilizará por defecto para la declaración del 'Importe inafecto' " +
                                "en las facturas de proveedor generadas en SAP (Company.DefTaxCode1).");
                        }

                        //dDocTotalInME = expense.Currency == mainCurr.CurrCode ? 0 : (expense.DocTotalInFC ?? 0);
                        //dDocTotalInMN = GetValueInMN(cnn, company, expense, out dExchRate, (expense.DocTotalIn ?? 0), dDocTotalInME);

                        oPurchaseInvoice.Lines.Add();
                        oPurchaseInvoice.Lines.AccountCode = sExpenseAccount;
                        oPurchaseInvoice.Lines.ItemDescription = expense.Category.CategName;

                        oPurchaseInvoice.Lines.Currency = expense.Currency;
                        if (IsForeingCurrency) oPurchaseInvoice.Lines.Rate = Convert.ToDouble(expense.ExchRateSC);
                        oPurchaseInvoice.Lines.TaxCode = company.DefTaxCode1;
                        //oPurchaseInvoice.Lines.Price = Convert.ToDouble(expense.Currency == mainCurr.CurrCode ? dDocTotalInMN : dDocTotalInME);
                        oPurchaseInvoice.Lines.LineTotal = Convert.ToDouble(expense.DocTotalInSC);
                        //oPurchaseInvoice.Lines.PriceAfterVAT = Convert.ToDouble(expense.Currency == mainCurr.CurrCode ? dDocTotalInMN : dDocTotalInME);
                        oPurchaseInvoice.Lines.RowTotalFC = Convert.ToDouble(IsForeingCurrency ? expense.DocTotalInFC : 0);
                        oPurchaseInvoice.Lines.CostingCode = expense.CostCntr1;
                        oPurchaseInvoice.Lines.CostingCode2 = expense.CostCntr2;
                        oPurchaseInvoice.Lines.CostingCode3 = expense.CostCntr3;
                        oPurchaseInvoice.Lines.CostingCode4 = expense.CostCntr4;
                        oPurchaseInvoice.Lines.CostingCode5 = expense.CostCntr5;
                        oPurchaseInvoice.Lines.ProjectCode = expense.Project;
                    }

                    if (((expense.OthrTaxAmnt ?? 0) + (expense.OthrTaxAmntFC ?? 0)) > 0) // Nueva línea para el importe en "Otros impuestos".
                    {
                        if (string.IsNullOrEmpty(company.DefTaxCode2))
                        {
                            throw new System.Exception("No se ha definido el código de impuesto que se utilizará por defecto para la declaración de 'Otros impuestos' " +
                                "en las facturas de proveedor generadas en SAP (Company.DefTaxCode2).");
                        }

                        //dOthrTaxAmntME = expense.Currency == mainCurr.CurrCode ? 0 : (expense.OthrTaxAmntFC ?? 0);
                        //dOthrTaxAmntMN = GetValueInMN(cnn, company, expense, out dExchRate, (expense.OthrTaxAmnt ?? 0), dOthrTaxAmntME);

                        oPurchaseInvoice.Lines.Add();
                        oPurchaseInvoice.Lines.AccountCode = sExpenseAccount;
                        oPurchaseInvoice.Lines.ItemDescription = expense.Category.CategName;

                        oPurchaseInvoice.Lines.Currency = expense.Currency;
                        if (IsForeingCurrency) oPurchaseInvoice.Lines.Rate = Convert.ToDouble(expense.ExchRateSC);
                        oPurchaseInvoice.Lines.TaxCode = company.DefTaxCode2;
                        //oPurchaseInvoice.Lines.Price = Convert.ToDouble(expense.Currency == mainCurr.CurrCode ? dOthrTaxAmntMN : dOthrTaxAmntME);
                        oPurchaseInvoice.Lines.LineTotal = Convert.ToDouble(expense.OthrTaxAmntSC);
                        //oPurchaseInvoice.Lines.PriceAfterVAT = Convert.ToDouble(expense.Currency == mainCurr.CurrCode ? dOthrTaxAmntMN : dOthrTaxAmntME);
                        oPurchaseInvoice.Lines.RowTotalFC = Convert.ToDouble(IsForeingCurrency ? expense.OthrTaxAmntFC : 0);
                        oPurchaseInvoice.Lines.CostingCode = expense.CostCntr1;
                        oPurchaseInvoice.Lines.CostingCode2 = expense.CostCntr2;
                        oPurchaseInvoice.Lines.CostingCode3 = expense.CostCntr3;
                        oPurchaseInvoice.Lines.CostingCode4 = expense.CostCntr4;
                        oPurchaseInvoice.Lines.CostingCode5 = expense.CostCntr5;
                        oPurchaseInvoice.Lines.ProjectCode = expense.Project;
                    }

                    // Mejora Impuesto Bolsa Plástica inicio
                    if (expense.HasPlacticBagTax ?? false)
                    {
                        if (string.IsNullOrEmpty(company.DefAccount13))
                        {
                            throw new System.Exception("No se ha definido la cuenta contable que se utilizará por defecto para la declaración de 'Impuesto ICBPER' " +
                                "en las facturas de proveedor generadas en SAP (Company.DefAccount13).");
                        }

                        if (string.IsNullOrEmpty(company.DefTaxCodeICBPER))
                        {
                            throw new System.Exception("No se ha definido el código de impuesto que se utilizará por defecto para la declaración de 'Impuesto ICBPER' " +
                                "en las facturas de proveedor generadas en SAP (Company.DefTaxCodeICBPER).");
                        }

                        if (string.IsNullOrEmpty(company.DefAccount14))
                        {
                            throw new System.Exception("No se ha definido la cuenta contable que se utilizará por defecto para la declaración de 'Impuesto Bolsa Plástica' " +
                                "en las facturas de proveedor generadas en SAP (Company.DefAccount14).");
                        }

                        if (string.IsNullOrEmpty(company.DefTaxCodePlasticBag))
                        {
                            throw new System.Exception("No se ha definido el código de impuesto que se utilizará por defecto para la declaración de 'Impuesto Bolsa Plástica' " +
                                "en las facturas de proveedor generadas en SAP (Company.DefTaxCodePlasticBag).");
                        }

                        //Impuesto ICBPER
                        oPurchaseInvoice.Lines.Add();
                        oPurchaseInvoice.Lines.AccountCode = company.DefAccount13;
                        oPurchaseInvoice.Lines.ItemDescription = "ICBPER";
                        oPurchaseInvoice.Lines.Currency = expense.Currency;
                        if (IsForeingCurrency) oPurchaseInvoice.Lines.Rate = Convert.ToDouble(expense.ExchRateSC);
                        oPurchaseInvoice.Lines.TaxCode = company.DefTaxCodeICBPER;
                        oPurchaseInvoice.Lines.LineTotal = Convert.ToDouble(expense.PlasticBagTaxAmmount);
                        oPurchaseInvoice.Lines.RowTotalFC = Convert.ToDouble(IsForeingCurrency ? expense.PlasticBagTaxAmmount : 0);
                        oPurchaseInvoice.Lines.CostingCode = expense.CostCntr1;
                        oPurchaseInvoice.Lines.CostingCode2 = expense.CostCntr2;
                        oPurchaseInvoice.Lines.CostingCode3 = expense.CostCntr3;
                        oPurchaseInvoice.Lines.CostingCode4 = expense.CostCntr4;
                        oPurchaseInvoice.Lines.CostingCode5 = expense.CostCntr5;
                        oPurchaseInvoice.Lines.ProjectCode = expense.Project;
                        oPurchaseInvoice.Lines.UserFields.Fields.Item("U_MSSL_ICBPER").Value = "SI";

                        //Valor Bolsa Plástica
                        //--Verificamos que el valor de bolsa plástica tenga valor diferente a nulo o cero
                        //--ya que SAP no permite valores en cero
                        if (!(expense.PlasticBagValue == null || expense.PlasticBagValue == 0))
                        {
                            oPurchaseInvoice.Lines.Add();
                            oPurchaseInvoice.Lines.AccountCode = company.DefAccount14;
                            oPurchaseInvoice.Lines.ItemDescription = "BOLSA PLÁSTICA";
                            oPurchaseInvoice.Lines.Currency = expense.Currency;
                            if (IsForeingCurrency) oPurchaseInvoice.Lines.Rate = Convert.ToDouble(expense.ExchRateSC);
                            oPurchaseInvoice.Lines.TaxCode = company.DefTaxCodePlasticBag;
                            oPurchaseInvoice.Lines.LineTotal = Convert.ToDouble(expense.PlasticBagValue);
                            oPurchaseInvoice.Lines.RowTotalFC = Convert.ToDouble(IsForeingCurrency ? expense.PlasticBagValue : 0);
                            oPurchaseInvoice.Lines.CostingCode = expense.CostCntr1;
                            oPurchaseInvoice.Lines.CostingCode2 = expense.CostCntr2;
                            oPurchaseInvoice.Lines.CostingCode3 = expense.CostCntr3;
                            oPurchaseInvoice.Lines.CostingCode4 = expense.CostCntr4;
                            oPurchaseInvoice.Lines.CostingCode5 = expense.CostCntr5;
                            oPurchaseInvoice.Lines.ProjectCode = expense.Project;
                        }

                    }
                    //Mejora Impuesto Bolsa Plástica final

                    //var save = oPurchaseInvoice.GetAsXML();


                    if (oPurchaseInvoice.Add() != 0)
                    {
                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                        errorMessage = $"DI API ERROR (oPurchaseInvoice) :: Gasto folio N° {expense.FolioPref}-{expense.FolioNum} :: [{errorCode}] {errorMessage}";

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                            ObjectSubType = (int)ExpenseDocSubTypeEnum.Registro_de_compras,
                            ObjectID = expense.Id,
                            ActivityCode = errorCode.ToString(),
                            ActivityMessage = errorMessage
                        };

                        throw new System.Exception(errorMessage);
                    }
                    else
                    {
                        isSuccess = true;
                    }
                }

                //var save = oPurchaseInvoice.GetAsXML();


                if (isSuccess)
                {
                    if (purchaseInvoice == -1)
                    {
                        oPurchaseInvoice.GetByKey(int.Parse(cnn.oCompany.GetNewObjectKey()));
                    }

                    //expense.TaxAmount = decimal.Parse(oPurchaseInvoice.Lines.AppliedTax.ToString());
                    //expense.TaxAmountFC = decimal.Parse(oPurchaseInvoice.Lines.AppliedTaxFC.ToString());

                    expense.IsIntegrated = true;
                    expense.IntegrationDate = DateTime.Now;
                    expense.IntegrationCode = oPurchaseInvoice.DocEntry.ToString();
                    expense.IntegrationType = (int)ExpenseIntegrationTypeEnum.Factura_de_proveedor;
                    if (!expense.DocAccDate.HasValue)
                    {
                        expense.DocAccDate = expReport.CloseDate;
                    }

                    if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo && expReport.IdFund.HasValue)
                    {
                        // Creamos el asiento que aplica al fondo (caja chica, entrega a rendir, vale provisional)
                        fundTransac = new FundTransac()
                        {
                            IdCompany = expReport.IdCompany,
                            IdFund = expReport.IdFund.Value,
                            AccountCode = sExpenseAccount,
                            TransCurr = expense.Currency,
                            TransDate = expense.DocDate.Date,
                            TransAccDate = expense.DocAccDate.Value.Date,
                            TransRate = expense.ExchRateSC,
                            TransType = (int)FundTransTypeEnum.Cargo,
                            TransSubType = (int)FundTransSubTypeEnum.Rendición,
                            PaymentMethod = (int)FundTransPaymentMethodEnum.Efectivo,
                            //OperationCode = oPurchaseInvoice.DocEntry.ToString(),                       
                            Comment = expense.Comments,
                            IdExpense = expense.Id,
                            IdExpReport = expReport.Id,
                            IsIntegrated = false,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            IdCreaUser = 0,
                            Debit = 0,
                            FCDebit = 0,
                            StatusSAP = (int)FundRefundStatusSAPEnum.No_Migrado
                        };

                        if (!string.IsNullOrEmpty(expense.RetCode))
                        {
                            expense.RetAmount = Convert.ToDecimal(oPurchaseInvoice.WithholdingTaxData.WTAmount);
                            expense.RetAmountFC = Convert.ToDecimal(oPurchaseInvoice.WithholdingTaxData.WTAmountFC);
                        }

                        fundTransac.Credit = expense.SumApplied;
                        fundTransac.FCCredit = expense.AppliedFC;
                        fundTransac.TransAmnt = expense.SumApplied;
                        fundTransac.FCTransAmnt = expense.AppliedFC;

                        fundTransacToCreate.Add(fundTransac);
                    }
                    if (expReport.Type == (int)ExpReportTypeEnums.Reembolso_de_gastos)
                    {
                        // Cancelamos la factura de proveedor con la cuenta transitoria
                        oVendorPayments = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oVendorPayments);

                        oVendorPayments.CardCode = oPurchaseInvoice.CardCode;
                        oVendorPayments.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;
                        if (!string.IsNullOrEmpty(expense.RetCode) && (expense.RetAmount + expense.RetAmountFC) > 0)
                        {
                            oVendorPayments.DocDate = DateTime.Today;
                            oVendorPayments.DueDate = DateTime.Today;
                        }
                        else
                        {
                            oVendorPayments.DocDate = oPurchaseInvoice.DocDate;
                            oVendorPayments.DueDate = oPurchaseInvoice.DocDueDate;
                        }

                        oVendorPayments.TaxDate = oPurchaseInvoice.TaxDate;
                        oVendorPayments.DocCurrency = oPurchaseInvoice.DocCurrency;
                        if (IsForeingCurrency) oVendorPayments.DocRate = Convert.ToDouble(expense.ExchRateSC);
                        oVendorPayments.CashAccount = policy.BridgeAccount ?? company.DefTempAccount;
                        oVendorPayments.CashSum = Convert.ToDouble(IsForeingCurrency ? expense.AppliedFC : expense.AppliedSC);
                        oVendorPayments.Remarks = oPurchaseInvoice.Comments;
                        oVendorPayments.JournalRemarks = oPurchaseInvoice.JournalMemo;

                        #region Campos de usuario
                        oVendorPayments.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                        oVendorPayments.UserFields.Fields.Item("U_SCR_TOS").Value = "8";
                        oVendorPayments.UserFields.Fields.Item("U_SCR_COS").Value = expense.Id.ToString();
                        oVendorPayments.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                        #endregion
                        #region Campos de usuario - Localización
                        if (company.IsMSSLocalization)
                        {
                            oVendorPayments.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                        }
                        #endregion

                        oVendorPayments.Invoices.DocEntry = oPurchaseInvoice.DocEntry;
                        oVendorPayments.Invoices.InvoiceType = SAPbobsCOM.BoRcptInvTypes.it_PurchaseInvoice;
                        oVendorPayments.Invoices.DiscountPercent = 0;
                        oVendorPayments.Invoices.SumApplied = Convert.ToDouble(expense.AppliedSC);
                        oVendorPayments.Invoices.AppliedFC = Convert.ToDouble(IsForeingCurrency ? expense.AppliedFC : 0);

                        //var result = oVendorPayments.GetAsXML();

                        if (oVendorPayments.Add() != 0)
                        {
                            cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                            errorMessage = $"DI API ERROR (oVendorPayments) :: Gasto con folio N° {expense.FolioPref}-{expense.FolioNum} :: [{errorCode}] {errorMessage}";
                            activity = new ServiceActivity()
                            {
                                IdCompany = company.Id,
                                ActivityType = (int)ActivityTypeEnum.Error,
                                ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                                ObjectSubType = (int)ExpenseDocSubTypeEnum.Registro_de_compras,
                                ObjectID = expense.Id,
                                ActivityCode = errorCode.ToString(),
                                ActivityMessage = errorMessage
                            };

                            throw new System.Exception(errorMessage);
                        }
                        else
                        {
                            expense.PaymentDocEntry = cnn.oCompany.GetNewObjectKey();
                        }
                    }

                    expensesToUpdate.Add(expense);
                }
                #endregion
            }
            catch (Exception ex)
            {
                bSucess = false;
                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                        ObjectSubType = -1,
                        ObjectID = expense.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = ex.Message
                    };
                }

                var parentActivity = new ServiceActivity()
                {
                    IdCompany = company.Id,
                    ActivityType = (int)ActivityTypeEnum.Error,
                    ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                    ObjectSubType = expReport.Type,
                    ObjectID = expReport.Id,
                    ActivityCode = "-9999",
                    ActivityMessage = $"Ha surgido errores durante el procesamiento de algunos gastos del actual informe :: Informe código {expReport.ReportNbr}"
                };

                ResponseModel<ResponseDTO> resultactivity = ActivityDAO.CreateActivity(parentActivity);

                ///modificacion nueva version 2.0
                ///
                parentActivity.Id = resultactivity.Entity.Id;

                activity.IdActivity = parentActivity.Id;

                //parentActivity = ActivityDAO.CreateActivity(parentActivity);
                //activity.IdActivity = parentActivity.Id;

                if (parentActivity != null)
                {
                    if (parentActivity.ObjectType == (int)ActivityObjectTypeEnum.Informe_de_gastos)
                    {
                        var rsultado = ActivityDAO.UpdateServiceActivity(parentActivity);
                    }
                }
            }
            finally
            {
                try
                {
                    if (activity != null)
                    {
                        ResponseModel<ResponseDTO> resultactivity = ActivityDAO.CreateActivity(activity);

                        ///modificacion nueva version 2.0
                        ///
                        activity.Id = resultactivity.Entity.Id;

                        //var rpt = ActivityDAO.CreateActivity(activity);
                        //activity.Id = rpt.Id;

                        if (activity.ObjectType == (int)ActivityObjectTypeEnum.Gasto)
                        {
                            var rsultado = ActivityDAO.UpdateServiceActivity(activity);
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }

                cnn.ReleaseComObject(oPurchaseInvoice);
                oPurchaseInvoice = null;
                cnn.ReleaseComObject(oRecordset);
                oRecordset = null;
                cnn.ReleaseComObject(oVendorPayments);
                oVendorPayments = null;
            }
        }

        private string GetUserName(int idCreaUser)
        {
            string userName = string.Empty;
            try
            {
                if (idCreaUser != 0)
                {
                    var user = UserDAO.GetUserById(idCreaUser);
                    userName = user != null ? $"{user.FirstName} {user.LastName}" : "User name not found";
                }
                else
                {
                    userName = "SYSTEM";
                }
            }
            catch (Exception)
            {
                throw;
            }
            return userName;
        }

        private void GenerateExpenseDocSubType2(DIAPIConnection cnn,
                                                Company company,
                                                ExpReport expReport,
                                                ref List<Expense> expensesToUpdate,
                                                ref List<FundTransac> fundTransacToCreate,
                                                Fund fund,
                                                Policy policy,
                                                Expense expense,
                                                List<SeriesDocType> seriesDocTypes,
                                                ref bool bSucess)
        {
            string sDocSerie, sExpenseAccount;
            bool IsDiferentCurrency = false, IsForeingCurrency = false;
            FundTransac fundTransac;
            ServiceActivity activity = null;

            SAPbobsCOM.JournalEntries oJournalEntry = null;

            bool bChangeDocDate;
            try
            {
                #region Gasto_directo

                IsDiferentCurrency = (expReport.Currency != expense.Currency);
                IsForeingCurrency = expense.Currency != company.MainCurrency;

                sDocSerie = (from sdt in seriesDocTypes
                             where sdt.DocType == expense.DocType
                             && sdt.DocSubType == expense.DocSubType
                             select sdt.DocSerie).FirstOrDefault();

                sExpenseAccount = string.IsNullOrEmpty(expense.ExpenseAccount) ? expense.Category.AcctCode : expense.ExpenseAccount; // --> Debe ser "No asociada"

                oJournalEntry = (SAPbobsCOM.JournalEntries)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);

                //bChangeDocDate = ChangeDateOfDocument(cnn, company, expense.DocDate);
                DateTime dateToCheck = expense.DocAccDate.HasValue ? expense.DocAccDate.Value.Date : expReport.CloseDate.Value.Date;
                bChangeDocDate = ChangeDateOfDocument(cnn, company, dateToCheck);

                if (bChangeDocDate)
                {
                    throw new System.Exception($"Período Contable ({dateToCheck.ToString("MMMM")}) cerrado, actualice las fechas de contabilización de los gastos a migrar al SAP.");
                }

                if (!string.IsNullOrEmpty(sDocSerie)) oJournalEntry.Series = int.Parse(sDocSerie);
                oJournalEntry.Reference = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum).GetStringBySize(100);
                oJournalEntry.Indicator = expense.DocType;
                oJournalEntry.DueDate = expense.DocAccDate.HasValue ? expense.DocAccDate.Value.Date : expReport.CloseDate.Value.Date;//expense.DocDate; // -> Fecha de vencimiento
                //oJournalEntry.DueDate = bChangeDocDate ? DateTime.Today : expense.DocAccDate;//expense.DocDate; // -> Fecha de vencimiento
                //Mejora Gasto Directo respeta la fecha de contabiliación registrada en SICER
                oJournalEntry.ReferenceDate = expense.DocAccDate.HasValue ? expense.DocAccDate.Value.Date : expReport.CloseDate.Value.Date; // Fecha de contabilización
                //oJournalEntry.ReferenceDate = bChangeDocDate ? DateTime.Today : expense.DocAccDate; // Fecha de contabilización
                //oJournalEntry.ReferenceDate = bChangeDocDate ? DateTime.Today : expense.CreatedAt;//expense.DocDate; // -> Fecha de contabilización
                oJournalEntry.TaxDate = expense.DocDate;//bChangeDocDate ? DateTime.Today : expense.CreatedAt; // -> Fecha de documento
                oJournalEntry.VatDate = expense.DocDate; // -> Fecha IVA
                oJournalEntry.Memo = expense.Comments.GetStringBySize(50);

                //Campos de usuario (cabecera): 
                oJournalEntry.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                oJournalEntry.UserFields.Fields.Item("U_SCR_TOS").Value = "9";
                oJournalEntry.UserFields.Fields.Item("U_SCR_COS").Value = expense.Id.ToString();
                oJournalEntry.UserFields.Fields.Item("U_SCR_COP").Value = expReport.ReportNbr; //[SICER] Código ope. padre
                oJournalEntry.UserFields.Fields.Item("U_SCR_URN").Value = GetUserName(expense.IdCreaUser); //[SICER] Usuario rendidor
                oJournalEntry.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";

                oJournalEntry.Lines.AccountCode = sExpenseAccount; // --> Debe ser "No asociada"                                                                 
                oJournalEntry.Lines.FCCurrency = (IsForeingCurrency ? expense.Currency : null);
                oJournalEntry.Lines.Debit = Convert.ToDouble(expense.DocTotalSC);
                oJournalEntry.Lines.FCDebit = Convert.ToDouble(IsForeingCurrency ? expense.DocTotalFC : 0); //Convert.ToDouble(expense.DocTotalFC);
                oJournalEntry.Lines.Credit = 0;
                oJournalEntry.Lines.FCCredit = 0;
                oJournalEntry.Lines.TaxDate = expense.DocDate;
                oJournalEntry.Lines.DueDate = expense.DocDate;
                oJournalEntry.Lines.CostingCode = expense.CostCntr1;
                oJournalEntry.Lines.CostingCode2 = expense.CostCntr2;
                oJournalEntry.Lines.CostingCode3 = expense.CostCntr3;
                oJournalEntry.Lines.CostingCode4 = expense.CostCntr4;
                oJournalEntry.Lines.CostingCode5 = expense.CostCntr5;
                oJournalEntry.Lines.ProjectCode = expense.Project;

                //Campos de usuario (detalle): 
                oJournalEntry.Lines.UserFields.Fields.Item("U_SCR_ADJ").Value = GetExpenseFileRute(company.Id, expense.Id);  // RUTA DEL ARCHIVO ADJUNTO

                if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                {
                    BPartner bPClient = null;
                    FundRequest fundReq = null;
                    TpFund tpFund = null;

                    bPClient = (expReport.IdBPartner.HasValue ? BPartnerDAO.GetBPartnerById(expReport.IdBPartner.Value) : null);

                    if (fund != null && fund.IdFundRequest.HasValue)
                    {
                        fundReq = FundReqDAO.GetFundRequestById(fund.IdFundRequest.Value);
                        if (fundReq.IdTpFund.HasValue && tpFund == null)
                            tpFund = TpFundDAO.GetTpFundById(fundReq.IdTpFund.Value);
                    }
                    var expUser = UserDAO.GetUserById(expense.IdCreaUser);
                    var expTraces = ExpTraceDAO.GetExpTraceByIdExp(expense.Id);
                    if (expTraces != null && expTraces.Count == 0) expTraces = null;
                    var expTrace = expTraces == null ? null : (from et in expTraces where et.IdUser != expUser.Id orderby et.Id descending select et).FirstOrDefault();
                    var appUser = expTrace == null ? null : UserDAO.GetUserById(expTrace.IdUser);

                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_TPGT").Value = "GE";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_TPGT").Value = fund != null && fund.FundType == (int)FundTypeEnum.Vale_provisional ? "GC" : "GE";
                    //if (!string.IsNullOrEmpty(expense.StrUsFldVls_3)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_GSCL").Value = expense.StrUsFldVls_3;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_GSCL").Value = "FEST";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_PRFD").Value = tpFund != null ? "Y" : "N";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROPF").Value = tpFund != null ? tpFund.TpFundCode : "";

                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_CDSN").Value = bPClient != null ? bPClient.CardCode : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NMSN").Value = bPClient != null ? bPClient.CardName : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROS").Value = fundReq != null && !string.IsNullOrEmpty(fundReq.OrderCode) ? fundReq.OrderCode : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROSF").Value = fundReq != null ? fundReq.Code : "";

                    oJournalEntry.Lines.Reference1 = string.Join("-", expense.DocType == "DI" ? (expense.StrUsFldVls_1 ?? "") : expense.DocType, expense.FolioPref, expense.FolioNum);
                    //oJournalEntry.Lines.Reference1 = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum);
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_COCE").Value = category != null ? category.CategCode : "";
                    if (!string.IsNullOrEmpty(expense.StrUsFldVls_2)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_COCE").Value = expense.StrUsFldVls_2;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_DESCR").Value = expense.Comments.GetStringBySize(50);
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_MNPF").Value = expense.StrUsFldVls_7;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_MNPF").Value = tpFund != null ? tpFund.FundCurr : string.Empty;

                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_SLPU").Value = expUser != null ? expUser.AliasName : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_APPU").Value = appUser != null ? appUser.AliasName : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ESTREG").Value = "N";

                    if (!string.IsNullOrEmpty(expense.StrUsFldVls_1)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_TDGE").Value = expense.StrUsFldVls_1;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ABOR").Value = tpFund != null ? tpFund.EmployName : string.Empty;
                }

                oJournalEntry.Lines.Add();

                // Ahora lo aplicamos siempre a la transitoria para que podamos aplicar el mismo importe con un pago recibido al fondo desde la cuenta puente "company.DefTempAccount":
                oJournalEntry.Lines.AccountCode = policy.BridgeAccount ?? company.DefTempAccount;
                oJournalEntry.Lines.FCCurrency = (IsForeingCurrency ? expense.Currency : null);
                oJournalEntry.Lines.Debit = 0;
                oJournalEntry.Lines.FCDebit = 0;
                oJournalEntry.Lines.Credit = Convert.ToDouble(expense.DocTotalSC);
                oJournalEntry.Lines.FCCredit = Convert.ToDouble(IsForeingCurrency ? expense.DocTotalFC : 0); //Convert.ToDouble(expense.DocTotalFC);
                oJournalEntry.Lines.TaxDate = expense.DocDate;
                oJournalEntry.Lines.DueDate = expense.DocDate;

                oJournalEntry.Lines.Add();

                //var ojdtsave = oJournalEntry.GetAsXML();

                if (oJournalEntry.Add() != 0)
                {
                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                    errorMessage = $"DI API ERROR (oJournalEntry) :: Gasto folio N° {expense.FolioPref}-{expense.FolioNum} :: [{errorCode}] {errorMessage}";

                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                        ObjectSubType = (int)ExpenseDocSubTypeEnum.Gasto_directo,
                        ObjectID = expense.Id,
                        ActivityCode = errorCode.ToString(),
                        ActivityMessage = errorMessage
                    };

                    throw new System.Exception(errorMessage);
                }
                else
                {
                    var newTransId = cnn.oCompany.GetNewObjectKey();

                    expense.IsIntegrated = true;
                    expense.IntegrationDate = DateTime.Now;
                    expense.IntegrationCode = newTransId;
                    expense.IntegrationType = (int)ExpenseIntegrationTypeEnum.Registro_en_el_diario;
                    if (!expense.DocAccDate.HasValue)
                    {
                        expense.DocAccDate = expReport.CloseDate;
                    }

                    if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo && expReport.IdFund.HasValue)
                    {
                        // Creamos el asiento que aplica al fondo (caja chica, entrega a rendir, vale provisional)
                        fundTransac = new FundTransac()
                        {
                            IdCompany = expReport.IdCompany,
                            IdFund = expReport.IdFund.Value,
                            AccountCode = sExpenseAccount,
                            TransCurr = expense.Currency,
                            TransDate = expense.DocDate.Date,
                            TransAccDate = expense.DocAccDate.Value.Date,
                            TransRate = expense.ExchRateSC,
                            TransType = (int)FundTransTypeEnum.Cargo,
                            TransSubType = (int)FundTransSubTypeEnum.Rendición,
                            PaymentMethod = (int)FundTransPaymentMethodEnum.Efectivo,
                            OperationCode = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum),
                            Comment = expense.Comments,
                            IdExpense = expense.Id,
                            IdExpReport = expReport.Id,
                            IsDeleted = false,
                            IsIntegrated = false,
                            CreatedAt = DateTime.Now,
                            IdCreaUser = 0,
                            Debit = 0,
                            FCDebit = 0,
                            StatusSAP = (int)FundRefundStatusSAPEnum.No_Migrado
                        };

                        fundTransac.Credit = expense.SumApplied;
                        fundTransac.FCCredit = expense.AppliedFC;
                        fundTransac.TransAmnt = expense.SumApplied;
                        fundTransac.FCTransAmnt = expense.AppliedFC;

                        fundTransacToCreate.Add(fundTransac);
                    }

                    expensesToUpdate.Add(expense);
                }
                #endregion
            }
            catch (Exception ex)
            {
                bSucess = false;
                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                        ObjectSubType = -1,
                        ObjectID = expense.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = ex.Message
                    };
                }

                var parentActivity = new ServiceActivity()
                {
                    IdCompany = company.Id,
                    ActivityType = (int)ActivityTypeEnum.Error,
                    ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                    ObjectSubType = expReport.Type,
                    ObjectID = expReport.Id,
                    ActivityCode = "-9999",
                    ActivityMessage = $"Ha surgido errores durante el procesamiento de algunos gastos del actual informe :: Informe código {expReport.ReportNbr}"
                };

                ResponseModel<ResponseDTO> resultactivity = ActivityDAO.CreateActivity(parentActivity);

                ///modificacion nueva version 2.0
                ///
                parentActivity.Id = resultactivity.Entity.Id;

                activity.IdActivity = parentActivity.Id;

                //parentActivity = ActivityDAO.CreateActivity(parentActivity);
                //activity.IdActivity = parentActivity.Id;

                if (parentActivity != null)
                {
                    if (parentActivity.ObjectType == (int)ActivityObjectTypeEnum.Informe_de_gastos)
                    {
                        var rsultado = ActivityDAO.UpdateServiceActivity(parentActivity);
                    }
                }
            }
            finally
            {
                try
                {
                    //if (activity != null) ActivityDAO.CreateActivity(activity);
                    if (activity != null)
                    {
                        ResponseModel<ResponseDTO> resultactivity = ActivityDAO.CreateActivity(activity);

                        ///modificacion nueva version 2.0
                        ///
                        activity.Id = resultactivity.Entity.Id;

                        //var rpt = ActivityDAO.CreateActivity(activity);
                        //activity.Id = rpt.Id;

                        if (activity.ObjectType == (int)ActivityObjectTypeEnum.Gasto)
                        {
                            var rsultado = ActivityDAO.UpdateServiceActivity(activity);
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }

                cnn.ReleaseComObject(oJournalEntry);
                oJournalEntry = null;
            }
        }

        private void GenerateExpenseDocSubType3(DIAPIConnection cnn,
                                                Company company,
                                                ExpReport expReport,
                                                ref List<Expense> expensesToUpdate,
                                                ref List<TpFundTransac> tpFundTransacToCreate,
                                                ref List<FundTransac> fundTransacToCreate,
                                                Fund fund,
                                                Policy policy,
                                                Expense expense,
                                                string sFundAccount,
                                                List<SeriesDocType> seriesDocTypes,
                                                ref bool bSucess)
        {
            string sDocSerie, sCustomerCurrency, sExpenseAccount;
            bool IsExpenseFC = false, IsCustomerFC = false;
            decimal docTotalFC = 0;
            BPartner bPClient = null;
            FundTransac fundTransac;
            TpFundTransac tpFundTransac;
            ServiceActivity activity = null;

            SAPbobsCOM.JournalEntries oJournalEntry = null;

            try
            {
                #region Reembolso_a_cliente

                IsExpenseFC = expense.Currency != company.MainCurrency;

                bPClient = (expReport.IdBPartner.HasValue ? BPartnerDAO.GetBPartnerById(expReport.IdBPartner.Value) : null);

                sDocSerie = (from sdt in seriesDocTypes
                             where sdt.DocType == expense.DocType
                             && sdt.DocSubType == expense.DocSubType
                             select sdt.DocSerie).FirstOrDefault();

                sExpenseAccount = string.IsNullOrEmpty(expense.ExpenseAccount) ? expense.Category.AcctCode : expense.ExpenseAccount;

                string sControlAccount = string.Empty;
                string sOrderCodeName = string.Empty;

                if (expense.IdTpFund.HasValue)
                {
                    var tpFund = TpFundDAO.GetTpFundById(expense.IdTpFund.Value);
                    if (tpFund.FundCurr != company.MainCurrency)
                    {
                        if (IsExpenseFC == false && expense.DocTotalFC == 0)
                        {
                            // Recuperar la tasa de cambio y calcular el importe del gasto en moneda extranjera
                            var dExchRate = expense.ExchRateSC ?? GetCurrencyRate(cnn, tpFund.FundCurr, expense.DocDate);
                            docTotalFC = ConvertToForeignCurr(expense.DocTotal, dExchRate, company.NumberDecimal);
                        }
                        else
                        {
                            docTotalFC = expense.DocTotalFC;
                        }
                    }

                    tpFundTransac = new TpFundTransac()
                    {
                        IdCompany = expense.IdCompany,
                        IdTpFund = tpFund.Id,
                        AccountCode = sFundAccount,
                        TransCurr = expense.Currency,
                        TransDate = expense.DocDate,
                        TransRate = expense.ExchRateSC,
                        TransType = (int)TpFundTransTypeEnum.Cargo,
                        TransSubType = (int)TpFundTransSubTypeEnum.Gastos_de_clientes,
                        PaymentMethod = (int)TpFundTransPaymentMethodEnum.Ninguno,
                        OperationCode = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum),
                        Debit = 0,
                        FCDebit = 0,
                        Comment = string.Join("-", expense.FolioPref, expense.FolioNum),
                        IdExpense = expense.Id,
                        CreatedAt = DateTime.Now,
                        IdCreaUser = 0,
                        IsDeleted = false,
                        IsIntegrated = false
                    };

                    tpFundTransac.Credit = expense.DocTotalSC;
                    tpFundTransac.FCCredit = docTotalFC;
                    tpFundTransac.TransAmnt = expense.DocTotalSC;
                    tpFundTransac.FCTransAmnt = docTotalFC;

                    tpFundTransacToCreate.Add(tpFundTransac);

                    if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo && expReport.IdFund.HasValue)
                    {
                        // Creamos el asiento que aplica al fondo (caja chica, entrega a rendir, vale provisional)
                        fundTransac = new FundTransac()
                        {
                            IdCompany = expReport.IdCompany,
                            IdFund = expReport.IdFund.Value,
                            AccountCode = sExpenseAccount,
                            TransCurr = expense.Currency,
                            TransDate = expense.DocDate,
                            TransAccDate = expense.DocAccDate.HasValue ? expense.DocAccDate.Value : expReport.CloseDate.Value,
                            TransRate = expense.ExchRateSC,
                            TransType = (int)FundTransTypeEnum.Cargo,
                            TransSubType = (int)FundTransSubTypeEnum.Rendición,
                            PaymentMethod = (int)FundTransPaymentMethodEnum.Efectivo,
                            OperationCode = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum),
                            Comment = expense.Comments,
                            IdExpense = expense.Id,
                            IdExpReport = expReport.Id,
                            IsIntegrated = false,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            IdCreaUser = 0,
                            Debit = 0,
                            FCDebit = 0,
                            StatusSAP = (int)FundRefundStatusSAPEnum.Migrado
                        };

                        fundTransac.Credit = expense.SumApplied;
                        fundTransac.FCCredit = expense.AppliedFC;
                        fundTransac.TransAmnt = expense.SumApplied;
                        fundTransac.FCTransAmnt = expense.AppliedFC;

                        fundTransacToCreate.Add(fundTransac);
                    }

                    // Si tiene fondo de cliente, el asiento se genera en el tpFundTransac, no aquí. 
                    return;

                    //bAplicarAFondoDeCliente = true;

                    //tpFund = TpFundDAO.GetTpFundById(expense.IdTpFund.Value);
                    //bPClient = BPartnerDAO.GetBPartnerById(tpFund.IdBPartner);
                    //sCustomerCurrency = tpFund.FundCurr;
                    //sOrderCodeName = string.Join("-",tpFund.OrderCode, tpFund.OrderName);

                    //sControlAccount = tpFund.AccountCode;

                    //IsCustomerFC = sCustomerCurrency != company.MainCurrency;
                    //////if (sCustomerCurrency == expReport.Currency) // ¿Porqué la del informe y no la del gasto? Porque la moneda del gasto no se toma en cuenta. Se considera la moneda del vale = la moneda del informe                                       
                    ////if (sCustomerCurrency == expense.Currency)
                    ////{
                    ////    sControlAccount = tpFund.AccountCode;
                    ////    IsDiferentCurrency = false;
                    ////    //TODO BIEN
                    ////}
                    ////else
                    ////{
                    ////    sControlAccount = company.DefTempAccount;
                    ////    bAplicarAFondoDeCliente = false;
                    ////    IsDiferentCurrency = true;
                    ////}
                }
                else
                {
                    // OBTENER LA MONEDA DE COBRO DEL CLIENTE
                    if (expReport.IdBPartner.HasValue)
                    {
                        bPClient = BPartnerDAO.GetBPartnerById(expReport.IdBPartner.Value);

                        sCustomerCurrency = GetClientCurrency(company, bPClient.CardCode, expReport.OrderCode) ?? company.MainCurrency;
                        sOrderCodeName = string.Join("-", expReport.OrderCode, expReport.OrderName);
                        sControlAccount = (company.MainCurrency == sCustomerCurrency ? company.DefAccount7 : company.DefAccount8); // REM: "16291011" : "16292011" 

                        IsCustomerFC = sCustomerCurrency != company.MainCurrency;

                        if (IsCustomerFC)
                        {
                            if (IsExpenseFC == false && expense.DocTotalFC == 0)
                            {
                                // Recuperar la tasa de cambio y calcular el importe del gasto en moneda extranjera
                                var dExchRate = expense.ExchRateSC ?? GetCurrencyRate(cnn, sCustomerCurrency, expense.DocDate);
                                docTotalFC = ConvertToForeignCurr(expense.DocTotal, dExchRate, company.NumberDecimal);
                            }
                            else
                            {
                                docTotalFC = expense.DocTotalFC;
                            }
                        }
                    }
                    else
                    {
                        throw new System.Exception("No se ha identificado el Id del cliente para el gasto a nombre del cliente en el actual reembolso.");
                    }
                }

                oJournalEntry = (SAPbobsCOM.JournalEntries)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);

                if (!string.IsNullOrEmpty(sDocSerie)) oJournalEntry.Series = int.Parse(sDocSerie);
                oJournalEntry.Reference = string.Join("-", expense.DocType, expense.FolioPref, expense.FolioNum).GetStringBySize(100);
                oJournalEntry.Indicator = expense.DocType;
                oJournalEntry.DueDate = expense.DocDate;
                oJournalEntry.ReferenceDate = expense.DocDate;
                oJournalEntry.TaxDate = expense.DocDate;
                oJournalEntry.VatDate = expense.DocDate;
                oJournalEntry.Memo = expense.Comments.GetStringBySize(50);

                //Campos de usuario (cabecera): 
                oJournalEntry.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                oJournalEntry.UserFields.Fields.Item("U_SCR_TOS").Value = "10";
                oJournalEntry.UserFields.Fields.Item("U_SCR_COS").Value = expense.Id.ToString();
                oJournalEntry.UserFields.Fields.Item("U_SCR_COP").Value = expReport.ReportNbr; //[SICER] Código ope. padre
                oJournalEntry.UserFields.Fields.Item("U_SCR_URN").Value = GetUserName(expense.IdCreaUser); //[SICER] Usuario rendidor
                oJournalEntry.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";

                oJournalEntry.Lines.AccountCode = sControlAccount;
                oJournalEntry.Lines.ShortName = bPClient.CardCode;
                oJournalEntry.Lines.FCCurrency = (IsCustomerFC ? sCustomerCurrency : null);
                oJournalEntry.Lines.Debit = Convert.ToDouble(expense.DocTotalSC);
                //oJournalEntry.Lines.FCDebit = Convert.ToDouble(company.MainCurrency == expReport.Currency ? 0 : IsForeingCurrency ? expense.DocTotalFC : 0);
                oJournalEntry.Lines.FCDebit = Convert.ToDouble(IsCustomerFC ? docTotalFC : 0);
                oJournalEntry.Lines.Credit = 0;
                oJournalEntry.Lines.FCCredit = 0;
                oJournalEntry.Lines.TaxDate = expense.DocDate;
                oJournalEntry.Lines.DueDate = expense.DocDate;

                //Campos de usuario: 
                oJournalEntry.Lines.UserFields.Fields.Item("U_SCR_ADJ").Value = GetExpenseFileRute(company.Id, expense.Id);  // RUTA DEL ARCHIVO ADJUNTO                            

                if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                {
                    FundRequest fundReq = null;
                    if (fund != null && fund.IdFundRequest.HasValue)
                    {
                        fundReq = FundReqDAO.GetFundRequestById(fund.IdFundRequest.Value);
                        //if (fundReq.IdTpFund.HasValue && tpFund == null)
                        //    tpFund = TpFundDAO.GetTpFundById(fundReq.IdTpFund.Value); //SIN FONDO DE CLIENTE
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
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_PRFD").Value = "N";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROPF").Value = ""; // Sin fondo de cliente, no hay tpFund.TpFundCode 
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROSF").Value = fundReq != null ? fundReq.Code : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ABOR").Value = ""; // Sin fondo de cliente, no hay tpFund.EmployName
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROS").Value = sOrderCodeName;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_MNPF").Value = sCustomerCurrency;
                    if (!string.IsNullOrEmpty(expense.StrUsFldVls_2)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_COCE").Value = expense.StrUsFldVls_2;
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_DESCR").Value = expense.Comments.GetStringBySize(50);
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_SLPU").Value = expUser != null ? expUser.AliasName : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_APPU").Value = appUser != null ? appUser.AliasName : "";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    if (!string.IsNullOrEmpty(expense.StrUsFldVls_1)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_TDGE").Value = expense.StrUsFldVls_1;

                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ESTREG").Value = "N";
                    oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_GSCL").Value = "FCLI";

                    ///Fin de la actualización


                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_TPGT").Value = "GC";
                    ////if (!string.IsNullOrEmpty(expense.StrUsFldVls_3)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_GSCL").Value = expense.StrUsFldVls_3;
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_GSCL").Value = "FCLI";
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_PRFD").Value = tpFund != null ? "Y" : "N";
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROPF").Value = tpFund != null ? tpFund.TpFundCode : "";

                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_CDSN").Value = bPClient != null ? bPClient.CardCode : "";
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NMSN").Value = bPClient != null ? bPClient.CardName : "";
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROS").Value = sOrderCodeName; //fundReq != null && !string.IsNullOrEmpty(fundReq.OrderCode) ? fundReq.OrderCode : (expReport.OrderCode ?? "");
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_NROSF").Value = fundReq != null ? fundReq.Code : "";

                    //oJournalEntry.Lines.Reference1 = string.Join("-", expense.DocType == "DI" ? (expense.StrUsFldVls_1 ?? "") : expense.DocType, expense.FolioPref, expense.FolioNum);

                    //oJournalEntry.Lines.AdditionalReference = expense.BPartner != null ? expense.BPartner.CardCode.GetStringBySize(27) : "";
                    //oJournalEntry.Lines.Reference2 = expense.BPartner != null ? expense.BPartner.CardName.GetStringBySize(100) : "";

                    ////oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_COCE").Value = category != null ? category.CategCode : "";
                    //if (!string.IsNullOrEmpty(expense.StrUsFldVls_2)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_COCE").Value = expense.StrUsFldVls_2;
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_DESCR").Value = expense.Comments.GetStringBySize(50);
                    ////oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_MNPF").Value = expense.StrUsFldVls_7;
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_MNPF").Value = tpFund != null ? tpFund.FundCurr : string.Empty;

                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_SLPU").Value = expUser != null ? expUser.AliasName : "";
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_APPU").Value = appUser != null ? appUser.AliasName : "";
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ESTREG").Value = "N";

                    //if (!string.IsNullOrEmpty(expense.StrUsFldVls_1)) oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_TDGE").Value = expense.StrUsFldVls_1;
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    //oJournalEntry.Lines.UserFields.Fields.Item("U_MSS_ABOR").Value = tpFund != null ? tpFund.EmployName : string.Empty;
                }

                oJournalEntry.Lines.Add();

                //oJournalEntry.Lines.AccountCode = sFundAccount;
                //oJournalEntry.Lines.ShortName = requestUser.EmployCod;
                oJournalEntry.Lines.AccountCode = policy.BridgeAccount ?? company.DefTempAccount; //Cambiamos a la no asociada para que se compense - Cambio a raíz de la reunión del 15/05/2020
                oJournalEntry.Lines.FCCurrency = (IsCustomerFC ? sCustomerCurrency : null);
                oJournalEntry.Lines.Debit = 0;
                oJournalEntry.Lines.FCDebit = 0;
                oJournalEntry.Lines.Credit = Convert.ToDouble(expense.DocTotalSC);
                //oJournalEntry.Lines.FCCredit = Convert.ToDouble(company.MainCurrency == expReport.Currency ? 0 : IsForeingCurrency ? expense.DocTotalFC : 0);
                oJournalEntry.Lines.FCCredit = Convert.ToDouble(IsCustomerFC ? docTotalFC : 0);
                oJournalEntry.Lines.TaxDate = expense.DocDate;
                oJournalEntry.Lines.DueDate = expense.DocDate;

                oJournalEntry.Lines.Add();

                //var ojdtsave = oJournalEntry.GetAsXML();

                if (oJournalEntry.Add() != 0)
                {
                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                    errorMessage = $"DI API ERROR (oJournalEntry) :: Gasto folio N° {expense.FolioPref}-{expense.FolioNum} :: [ {errorCode} ] {errorMessage} ";

                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                        ObjectSubType = (int)ExpenseDocSubTypeEnum.Reembolso_a_cliente,
                        ObjectID = expense.Id,
                        ActivityCode = errorCode.ToString(),
                        ActivityMessage = errorMessage
                    };

                    throw new System.Exception(errorMessage);
                }
                else
                {
                    string newTransId = cnn.oCompany.GetNewObjectKey();

                    expense.IsIntegrated = true;
                    expense.IntegrationDate = DateTime.Now;
                    expense.IntegrationCode = newTransId;
                    expense.IntegrationType = (int)ExpenseIntegrationTypeEnum.Registro_en_el_diario;
                    if (!expense.DocAccDate.HasValue)
                    {
                        expense.DocAccDate = expReport.CloseDate;
                    }

                    if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo && expReport.IdFund.HasValue)
                    {
                        // Creamos el asiento que aplica al fondo (caja chica, entrega a rendir, vale provisional)
                        fundTransac = new FundTransac()
                        {
                            IdCompany = expReport.IdCompany,
                            IdFund = expReport.IdFund.Value,
                            AccountCode = sControlAccount,
                            TransCurr = expense.Currency,
                            TransDate = expense.DocDate,
                            TransAccDate = expense.DocAccDate.Value,
                            TransRate = expense.ExchRateSC,
                            TransType = (int)FundTransTypeEnum.Cargo,
                            TransSubType = (int)FundTransSubTypeEnum.Rendición,
                            PaymentMethod = (int)FundTransPaymentMethodEnum.Efectivo,
                            //OperationCode = oPurchaseInvoice.DocEntry.ToString(),                       
                            Comment = expense.Comments,
                            IdExpense = expense.Id,
                            IdExpReport = expReport.Id,
                            IsIntegrated = false,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            IdCreaUser = 0,
                            Debit = 0,
                            FCDebit = 0,
                            StatusSAP = (int)FundRefundStatusSAPEnum.Migrado
                        };

                        //fundTransac.IntegrationCode = newTransId;
                        //fundTransac.IntegrationType = (int)FundTransIntegrationTypeEnum.Registro_en_el_diario;
                        //fundTransac.IntegrationDate = DateTime.Now;

                        fundTransac.Credit = expense.SumApplied;
                        fundTransac.FCCredit = expense.AppliedFC;
                        fundTransac.TransAmnt = expense.SumApplied;
                        fundTransac.FCTransAmnt = expense.AppliedFC;

                        fundTransacToCreate.Add(fundTransac);
                    }

                    expensesToUpdate.Add(expense);
                }
                #endregion
            }
            catch (Exception ex)
            {
                bSucess = false;
                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                        ObjectSubType = -1,
                        ObjectID = expense.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = ex.Message
                    };
                }

                var parentActivity = new ServiceActivity()
                {
                    IdCompany = company.Id,
                    ActivityType = (int)ActivityTypeEnum.Error,
                    ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                    ObjectSubType = expReport.Type,
                    ObjectID = expReport.Id,
                    ActivityCode = "-9999",
                    ActivityMessage = $"Ha surgido errores durante el procesamiento de algunos gastos del actual informe :: Informe código {expReport.ReportNbr}"
                };

                //parentActivity = ActivityDAO.CreateActivity(parentActivity);

                ResponseModel<ResponseDTO> resultactivity = ActivityDAO.CreateActivity(parentActivity);

                ///modificacion nueva version 2.0
                ///
                parentActivity.Id = resultactivity.Entity.Id;

                activity.IdActivity = parentActivity.Id;

                if (parentActivity != null)
                {
                    if (parentActivity.ObjectType == (int)ActivityObjectTypeEnum.Informe_de_gastos)
                    {
                        var rsultado = ActivityDAO.UpdateServiceActivity(parentActivity);
                    }
                }
            }
            finally
            {
                try
                {
                    //if (activity != null) ActivityDAO.CreateActivity(activity);
                    if (activity != null)
                    {
                        ResponseModel<ResponseDTO> resultactivity = ActivityDAO.CreateActivity(activity);

                        ///modificacion nueva version 2.0
                        ///
                        activity.Id = resultactivity.Entity.Id;

                        //var rpt = ActivityDAO.CreateActivity(activity);
                        //activity.Id = rpt.Id;

                        if (activity.ObjectType == (int)ActivityObjectTypeEnum.Gasto)
                        {
                            var rsultado = ActivityDAO.UpdateServiceActivity(activity);
                        }
                    }
                }
                catch (Exception)
                {
                    throw;
                }

                cnn.ReleaseComObject(oJournalEntry);
                oJournalEntry = null;
            }
        }

        private void PerformPostTransactionOperations(DIAPIConnection cnn, Company company, User requestUser, ExpReport expReport, Policy policy)
        {
            string methodName = "MigrarInformesDeGasto/PerformPostTransactionOperations";
            //Este método fue diseñado para poder realizar operaciones que necesariamente se tiene que realizar después de haber cerrado la transacción de SAP. 
            SAPbobsCOM.Payments oIncomingPayment = null;
            SAPbobsCOM.Recordset oRecordset = null;
            ServiceActivity activity = null;
            MailModel mailModel;

            int docEntry;
            try
            {
                if (expReport.Type == (int)ExpReportTypeEnums.Reembolso_de_gastos
                    && company.ActPaymntAssess == false)
                {
                    bool IsFC = expReport.TransCurr != company.MainCurrency;
                    // Obtenemos el código de asiento del pago efectuado generado por el reembolso de gasto: 

                    docEntry = int.Parse(expReport.PaymentDocEntry);

                    oRecordset = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    oRecordset.DoQuery(Queries.GetOutgoingPaymentTransIdQuery(cnn.oCompany.DbServerType, docEntry));

                    if (oRecordset.RecordCount > 0)
                    {
                        docEntry = int.Parse(oRecordset.Fields.Item(0).Value.ToString());
                    }
                    else
                    {
                        throw new Exception("No se ha identificado el pago efectuado para relacionado a la apertura de fondo.");
                    }

                    // GENERAMOS EL PAGO RECIBIDO LUEGO DEL QUE SE HAYA CERRADO LA TRANSACCIÓN
                    oIncomingPayment = (SAPbobsCOM.Payments)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oIncomingPayments);
                    oIncomingPayment.CardCode = requestUser.EmployCod;
                    oIncomingPayment.DocType = SAPbobsCOM.BoRcptTypes.rSupplier;
                    oIncomingPayment.DocDate = expReport.TransDate;
                    oIncomingPayment.TaxDate = expReport.TransDate;
                    oIncomingPayment.DueDate = expReport.TransDate;
                    oIncomingPayment.DocCurrency = expReport.TransCurr;
                    oIncomingPayment.DocRate = Convert.ToDouble(IsFC ? expReport.TransRate.Value : 0);

                    oIncomingPayment.CashAccount = policy.BridgeAccount ?? company.DefTempAccount;
                    oIncomingPayment.CashSum = Convert.ToDouble(IsFC ? expReport.FCTransAmnt : expReport.SCTransAmnt);

                    oIncomingPayment.Invoices.DocEntry = docEntry;
                    oIncomingPayment.Invoices.InvoiceType = SAPbobsCOM.BoRcptInvTypes.it_JournalEntry;
                    oIncomingPayment.Invoices.DocLine = 1;
                    oIncomingPayment.Invoices.DiscountPercent = 0;
                    oIncomingPayment.Invoices.SumApplied = Convert.ToDouble(expReport.SCTransAmnt);
                    oIncomingPayment.Invoices.AppliedFC = Convert.ToDouble(IsFC ? expReport.FCTransAmnt : expReport.SCTransAmnt);

                    #region Campos de usuario
                    oIncomingPayment.UserFields.Fields.Item("U_MSS_ORPT").Value = "S";
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_COS").Value = expReport.ReportNbr ?? expReport.Id.ToString();
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_MGD").Value = "Y";
                    oIncomingPayment.UserFields.Fields.Item("U_SCR_TOS").Value = "7"; //Reembolso de gasto
                    #endregion
                    #region Campos de usuario - Localización
                    if (company.IsMSSLocalization)
                    {
                        oIncomingPayment.UserFields.Fields.Item("U_MSSL_TMP").Value = "009";
                    }
                    #endregion

                    if (oIncomingPayment.Add() != 0)
                    {
                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                        errorMessage = $"DI API ERROR (oIncomingPayment) :: Informe N° {expReport.ReportNbr} [Id#{expReport.Id}] :: [{errorCode}] {errorMessage}";

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                            ObjectSubType = (int)ExpReportTypeEnums.Reembolso_de_gastos,
                            ObjectID = expReport.Id,
                            ActivityCode = errorCode.ToString(),
                            ActivityMessage = errorMessage
                        };

                        expReport.IsIntegrated = false;
                        ExpReportDAO.UpdateExpReport(expReport);

                        throw new System.Exception(errorMessage);
                    }
                    else
                    {
                        expReport.IntegrationCode = cnn.oCompany.GetNewObjectKey();
                        expReport.IntegrationType = (int)ExpReportIntegrationTypeEnum.Pago_recibido;

                        ExpReportDAO.UpdateExpReport(expReport);

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Éxito,
                            ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                            ObjectSubType = (int)ExpReportTypeEnums.Reembolso_de_gastos,
                            ObjectID = expReport.Id,
                            IsHidden = true,
                            ActivityCode = "0",
                            ActivityMessage = "Se ha procesado el reembolso de gastos exitosamente."
                        };
                    }

                    mailModel = new MailModel()
                    {
                        To = requestUser.Email,
                        ToName = requestUser.FirstName.ToTitleCase(),
                        From = null,
                        IdCompany = company.Id,
                        BodyMessage = new string[] {
                                        $"El reembolso de gastos con código {expReport.ReportNbr} ha sido procesado.",
                                        "",
                                        "▪ Título del informe   : " + expReport.Title ?? "No especificado",
                                        "▪ Importe total        : " + string.Format("{0} {1}", expReport.Currency, expReport.ReportTotal.ToString("N" + company.NumberDecimal)),
                                        "▪ Importe abonado      : " + string.Format("{0} {1}", expReport.TransCurr, (expReport.TransAmnt).ToString("N" + company.NumberDecimal)),
                                        "▪ Fecha de operación   : " + (expReport.TransDate).ToString("dd/MM/yyyy"),
                                        "▪ Referencia           : " + expReport.OperationCode ?? expReport.Comment.GetStringBySize(255) ?? "No especificado",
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

                    NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);
                }
                else
                {
                    mailModel = new MailModel()
                    {
                        To = requestUser.Email,
                        ToName = requestUser.FirstName.ToTitleCase(),
                        From = null,
                        IdCompany = company.Id,
                        BodyMessage = new string[] {
                            $"Su informe de gastos con código { expReport.ReportNbr } ha atravesado todos los flujos de revisión existentes. ",
                            "",
                            "Accede al portal mediante el siguiente enlace para mayor información. "
                        },
                        Date = DateTime.Today.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-ES")).ToTitleCase(),
                        Subject = "Su informe de gastos ha sido procesado",
                        TypeMessage = (int)TypeMessageEnum.tme_confirm,
                        CodStatus = null,
                        LinkApproval = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.WEB.UriBaseAddress"),
                        LinkReject = "",
                        TextStatus = null
                    };

                    NotificationsDAO.SendEmail(mailModel, ApiHelper.ApiClient);
                }
            }
            catch (Exception ex)
            {
                var msg = $"[MigrarInformesDeGasto] (PerformPostTransactionOperations) Informe N° {expReport.Id} no procesado :: {ex.Message} ";

                if (activity == null || (activity != null && activity.ActivityType == (int)ActivityTypeEnum.Éxito))
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                        ObjectSubType = -1,
                        ObjectID = expReport.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = msg
                    };
                }

                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                //if (activity != null) ActivityDAO.CreateActivity(activity);
                if (activity != null)
                {
                    ResponseModel<ResponseDTO> resultactivity = ActivityDAO.CreateActivity(activity);

                    ///modificacion nueva version 2.0
                    ///
                    activity.Id = resultactivity.Entity.Id;

                    //var rpt = ActivityDAO.CreateActivity(activity);
                    //activity.Id = rpt.Id;

                    if (activity.ObjectType == (int)ActivityObjectTypeEnum.Gasto)
                    {
                        var rsultado = ActivityDAO.UpdateServiceActivity(activity);
                    }
                }
                cnn.ReleaseComObject(oIncomingPayment);
                oIncomingPayment = null;
                cnn.ReleaseComObject(oRecordset);
                oRecordset = null;
            }
        }

        private void MigrateObjectsToSICER(List<Expense> expensesToUpdate,
                                           List<BPartner> bPartnersToUpdate,
                                           List<TpFundTransac> tpFundTransacsToCreate,
                                           out List<TpFundTransac> tpFundTransacsCreated,
                                           List<FundTransac> fundTransacsToCreate,
                                           out List<FundTransac> fundTransacsCreated,
                                           ref ExpReport expReport)
        {
            tpFundTransacsCreated = new List<TpFundTransac>();
            fundTransacsCreated = new List<FundTransac>();
            foreach (var bPartner in bPartnersToUpdate)
            {
                //var partner = JsonConvert.SerializeObject(bPartner);

                BPartnerDAO.UpdateBPartner(bPartner);
            }

            foreach (var tpFundTransac in tpFundTransacsToCreate)
            {
                //string postData = new JavaScriptSerializer().Serialize(tpFundTransac);
                tpFundTransacsCreated.Add(TpFundTransacDAO.RegisterTpFundTransac(tpFundTransac));
            }

            foreach (var fundTransac in fundTransacsToCreate)
            {


                string postData = new JavaScriptSerializer().Serialize(fundTransac);

                var result = FundTransacDAO.Registrer(fundTransac);

                if (result.IdExpReport.HasValue && !result.IdExpense.HasValue)
                {
                    expReport.IntegrationCode = result.IntegrationCode;
                    expReport.IntegrationType = result.IntegrationType;
                }

                fundTransacsCreated.Add(result);
            }

            // AL ACTUALIZAR EL GASTO, EL FUNDREFUND (LQUIDACION) SE ACTUALIZA TAMBIEN SUMANDO EL IMPORTE DE CADA GASTO
            foreach (var expense in expensesToUpdate)
            {
                expense.IdUpdUser = 0;
                expense.UpdateAt = DateTime.Now;
                ExpenseDAO.UpdateExpense2(expense);
            }
        }

        private void ExecuteRollBack(List<Expense> expensesToUpdate,
                                     List<BPartner> bPartnersToUpdate,
                                     List<TpFundTransac> tpFundTransacCreated,
                                     List<FundTransac> fundTransacCreated,
                                     ExpReport expReport,
                                     FundRefund fundRefund)
        {
            string methodName = "MigrarInformesDeGasto/ExecuteRollBack";
            try
            {
                if (expensesToUpdate != null)
                {
                    foreach (var item in expensesToUpdate)
                    {
                        item.IsIntegrated = false;
                        item.IntegrationDate = null;
                        item.IntegrationCode = null;
                        item.IntegrationType = null;
                        item.IdFundRefund = null;
                        item.StatusSAP = 0;
                        if (!item.IdUpdUser.HasValue) { item.IdUpdUser = 0; }
                        item.IdUpdUser = 0;
                        item.UpdateAt = DateTime.Now;
                        ExpenseDAO.UpdateExpense2(item);
                    }
                }
            }
            catch (WebException we)
            {
                var msg = string.Empty;
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                SvrException error = new JavaScriptSerializer().Deserialize<SvrException>(reader.ReadToEnd());

                if (error != null)
                {
                    msg = $"[{error.Capa}.Exception] {error.Descripcion}. ";
                }
                else
                {
                    msg = "Error desconocido durante el proceso ExecuteRollBack. ";
                }


                Logger.LoggerInstance().LogError(we, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                //throw;
            }

            try
            {
                if (bPartnersToUpdate != null)
                {
                    foreach (var item in bPartnersToUpdate)
                    {
                        item.IsIntegrated = false;
                        item.IntegrationDate = null;
                        if (!item.IdUpdUser.HasValue) { item.IdUpdUser = 0; }

                        BPartnerDAO.UpdateBPartner(item);
                    }
                }
            }
            catch (WebException we)
            {
                var msg = string.Empty;
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                SvrException error = new JavaScriptSerializer().Deserialize<SvrException>(reader.ReadToEnd());

                if (error != null)
                {
                    msg = $"[{error.Capa}.Exception] {error.Descripcion}. ";
                }
                else
                {
                    msg = "Error desconocido durante el proceso ExecuteRollBack. ";
                }


                Logger.LoggerInstance().LogError(we, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                //throw;
            }

            try
            {
                if (tpFundTransacCreated != null)
                {
                    foreach (var item in tpFundTransacCreated)
                    {
                        if (!item.IdUpdUser.HasValue) { item.IdUpdUser = 0; }
                        TpFundTransacDAO.DeleteFundTransac(item);
                    }
                }
            }
            catch (WebException we)
            {
                var msg = string.Empty;
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                SvrException error = new JavaScriptSerializer().Deserialize<SvrException>(reader.ReadToEnd());

                if (error != null)
                {
                    msg = $"[{error.Capa}.Exception] {error.Descripcion}. ";
                }
                else
                {
                    msg = "Error desconocido durante el proceso ExecuteRollBack. ";
                }


                Logger.LoggerInstance().LogError(we, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                //throw;
            }

            try
            {
                if (fundTransacCreated != null)
                {
                    foreach (var item in fundTransacCreated)
                    {
                        if (!item.IdUpdUser.HasValue) { item.IdUpdUser = 0; }
                        FundTransacDAO.DeleteFundTransac(item);
                    }
                }
            }
            catch (WebException we)
            {
                var msg = string.Empty;
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                SvrException error = new JavaScriptSerializer().Deserialize<SvrException>(reader.ReadToEnd());

                if (error != null)
                {
                    msg = $"[{error.Capa}.Exception] {error.Descripcion}. ";
                }
                else
                {
                    msg = "Error desconocido durante el proceso ExecuteRollBack. ";
                }


                Logger.LoggerInstance().LogError(we, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                //throw;
            }

            try
            {
                if (expReport != null)
                {
                    expReport.IsIntegrated = false;
                    expReport.IntegrationDate = null;
                    expReport.IntegrationCode = null;
                    expReport.IntegrationType = null;
                    expReport.PaymentDocEntry = null;
                    if (!expReport.IdUpdUser.HasValue) { expReport.IdUpdUser = 0; }

                    ExpReportDAO.UpdateExpReport(expReport);
                }
            }
            catch (WebException we)
            {
                var msg = string.Empty;
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                SvrException error = new JavaScriptSerializer().Deserialize<SvrException>(reader.ReadToEnd());

                if (error != null)
                {
                    msg = $"[{error.Capa}.Exception] {error.Descripcion}. ";
                }
                else
                {
                    msg = "Error desconocido durante el proceso ExecuteRollBack. ";
                }


                Logger.LoggerInstance().LogError(we, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                //throw;
            }

            try
            {
                if (fundRefund != null)
                {
                    if (!fundRefund.IdUpdUser.HasValue) { fundRefund.IdUpdUser = 0; }
                    FundRefundDAO.DeleteFundRefund(fundRefund);
                }
            }
            catch (WebException we)
            {
                var msg = string.Empty;
                HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                SvrException error = new JavaScriptSerializer().Deserialize<SvrException>(reader.ReadToEnd());

                if (error != null)
                {
                    msg = $"[{error.Capa}.Exception] {error.Descripcion}. ";
                }
                else
                {
                    msg = "Error desconocido durante el proceso ExecuteRollBack. ";
                }


                Logger.LoggerInstance().LogError(we, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                //throw;
            }

        }

        #region Functions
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

        private static BPartner CreateBusinessPartnerInSAP(Company company, BPartner bPartner, DIAPIConnection cnn, ref ServiceActivity activity, string retCode = "")
        {
            SAPbobsCOM.BusinessPartners oBPartner;
            oBPartner = (SAPbobsCOM.BusinessPartners)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oBusinessPartners);

            if (string.IsNullOrEmpty(bPartner.CardCode))
                bPartner.CardCode = (bPartner.CardType == "S" ? "P" : "C") + bPartner.LicTradNum;

            if (!oBPartner.GetByKey(bPartner.CardCode))
            {
                oBPartner.CardCode = bPartner.CardCode;
                oBPartner.CardName = bPartner.CardName;
                oBPartner.CardType = bPartner.CardType == "S" ? SAPbobsCOM.BoCardTypes.cSupplier : SAPbobsCOM.BoCardTypes.cCustomer;
                oBPartner.FederalTaxID = bPartner.LicTradNum;

                if (company.IsMSSLocalization)
                {
                    if (bPartner.CardSubType == "F") // EXTRANJERO
                    {
                        oBPartner.UserFields.Fields.Item("U_MSSL_BTP").Value = "SND"; // TIPO DE PERSONA: SUJETO NO DOMICILIADO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BTD").Value = "0"; // TIPO DE DOCUMENTO: OTROS TIPOS DE DOCUMENTOS
                        oBPartner.UserFields.Fields.Item("U_MSSL_BAR").Value = bPartner.U_MSSL_BAR.HasValue ? (bPartner.U_MSSL_BAR.Value == true ? "Y" : "N") : "N"; // AGENTE DE RETENCIÓN: NO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BPH").Value = "N"; // AGENTE DE PERCEPCIÓN HIDRO.: NO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BVI").Value = "N"; // AGENTE DE PERC. VENTAS INT.: NO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BBC").Value = "N"; // BUEN CONTRIBUYENTE: NO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BEP").Value = "N"; // ENTIDAD EXCEPTUADA DE PERCE.: NO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BEC").Value = "1"; // ESTADO DEL CONTRIBUYENTE : ACTIVO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCC").Value = "1"; // CONDICIÓN DEL CONTRIBUYENTE: HABIDO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCD").Value = "2"; // CONDICIÓN DOMICILIARIA : NO DOMICILIADO
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCV").Value = "0"; // CONVENIO : NINGUNO
                    }
                    else
                    {
                        oBPartner.UserFields.Fields.Item("U_MSSL_BTP").Value = "TPJ"; // TIPO DE PERSONA: PERSONA JURÍDICA
                        oBPartner.UserFields.Fields.Item("U_MSSL_BTD").Value = "6"; // TIPO DE DOCUMENTO: REGISTRO ÚNICO DE CONTRIBUYENTES
                        oBPartner.Currency = "##";
                        oBPartner.UserFields.Fields.Item("U_MSSL_BEC").Value = bPartner.U_MSSL_BEC.HasValue ? (bPartner.U_MSSL_BEC.Value == true ? "1" : "2") : "1";
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCC").Value = bPartner.U_MSSL_BCC.HasValue ? (bPartner.U_MSSL_BCC.Value == true ? "1" : "2") : "1";
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCD").Value = bPartner.U_MSSL_BCD.HasValue ? (bPartner.U_MSSL_BCD.Value == true ? "1" : "2") : "1";
                        oBPartner.UserFields.Fields.Item("U_MSSL_BAR").Value = bPartner.U_MSSL_BAR.HasValue ? (bPartner.U_MSSL_BAR.Value == true ? "Y" : "N") : "N";
                    }
                }
                else
                {
                    if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_RASH)
                    {
                        oBPartner.UserFields.Fields.Item("U_MSSL_BEC").Value = bPartner.U_MSSL_BEC.HasValue ? (bPartner.U_MSSL_BEC.Value == true ? "1" : "2") : "1"; // ESTADO DEL CONTRIBUYENTE
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCC").Value = bPartner.U_MSSL_BCC.HasValue ? (bPartner.U_MSSL_BCC.Value == true ? "1" : "2") : "1"; // CONDICIÓN DEL CONTRIBUYENTE
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCD").Value = bPartner.U_MSSL_BCD.HasValue ? (bPartner.U_MSSL_BCD.Value == true ? "1" : "2") : "1"; // CONDICIÓN DOMICILIARIA
                        oBPartner.UserFields.Fields.Item("U_MSS_AR").Value = bPartner.U_MSSL_BAR.HasValue ? (bPartner.U_MSSL_BAR.Value == true ? "Y" : "N") : "N"; // AGENTE DE RETENCIÓN
                    }
                }

                if (!string.IsNullOrEmpty(retCode))
                {
                    oBPartner.WTCode = retCode;
                    oBPartner.SubjectToWithholdingTax = /*SAPbobsCOM.BoYesNoEnum.tYES;*/ (SAPbobsCOM.BoYesNoNoneEnum)SAPbobsCOM.BoYesNoNoneEnum.boYES;

                    oBPartner.BPWithholdingTax.WTCode = retCode;
                    oBPartner.BPWithholdingTax.Add();
                }

                if (oBPartner.Add() != 0)
                {
                    cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);

                    if (cnn.oCompany.InTransaction)
                        cnn.oCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                    throw new System.Exception($"DI API ERROR (SAPbobsCOM.BusinessPartners) :: SN código {oBPartner.CardCode} :: [{errorCode}] {errorMessage} ");
                }
                else
                {
                    bPartner.IsIntegrated = true;
                    bPartner.IntegrationDate = DateTime.Now;
                }
            }
            else
            {
                string firstWTCode = string.Empty;
                bool already = false;

                oBPartner.CardCode = bPartner.CardCode;
                oBPartner.CardName = bPartner.CardName;
                oBPartner.CardType = bPartner.CardType == "S" ? SAPbobsCOM.BoCardTypes.cSupplier : SAPbobsCOM.BoCardTypes.cCustomer;
                oBPartner.FederalTaxID = bPartner.LicTradNum;

                if (!(bPartner.U_MSSL_BAR ?? false))
                {
                    for (int i = 0; i < oBPartner.BPWithholdingTax.Count; i++)
                    {
                        oBPartner.BPWithholdingTax.SetCurrentLine(i);
                        if (oBPartner.BPWithholdingTax.WTCode == retCode)
                        {
                            already = true;
                        }
                    }

                    if (!already)
                    {
                        if (string.IsNullOrEmpty(firstWTCode)) firstWTCode = retCode;

                        //BPWithholdingTaxCollection WTTax = new BPWithholdingTaxCollection();
                        //WTTax.BPCode = oBPartner.CardCode;
                        //WTTax.WTCode = retCode;

                        oBPartner.BPWithholdingTax.WTCode = retCode;
                        oBPartner.BPWithholdingTax.Add();

                        if (!string.IsNullOrEmpty(firstWTCode))
                        {
                            oBPartner.WTCode = firstWTCode;
                            oBPartner.SubjectToWithholdingTax = /*SAPbobsCOM.BoYesNoEnum.tYES;*/ SAPbobsCOM.BoYesNoNoneEnum.boYES;
                        }

                        if (oBPartner.Update() != 0)
                        {
                            cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                            errorMessage = $"[MigrarInformesDeGasto][DI.API.Exception] (UpdateBusinessPartner) :: [{errorCode}] {errorMessage}";

                            activity = new ServiceActivity()
                            {
                                IdCompany = company.Id,
                                ActivityType = (int)ActivityTypeEnum.Error,
                                ObjectType = (int)ActivityObjectTypeEnum.Socio_de_negocio,
                                ObjectSubType = -1,
                                ObjectID = bPartner.Id,
                                ActivityCode = errorCode.ToString(),
                                ActivityMessage = errorMessage
                            };

                            throw new System.Exception(errorMessage);
                        }
                    }
                }


                bPartner.IsIntegrated = true;
                bPartner.IntegrationDate = DateTime.Now;
            }

            return bPartner;
        }

        private static BPartner UpdateBusinessPartnerInSAP(Company company, BPartner bPartner, DIAPIConnection cnn, ref ServiceActivity activity, string retCode = "")
        {
            SAPbobsCOM.BusinessPartners oBPartner;
            oBPartner = (SAPbobsCOM.BusinessPartners)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oBusinessPartners);
            string firstWTCode = string.Empty;

            if (oBPartner.GetByKey(bPartner.CardCode))
            {
                bool already = false;

                if (!(bPartner.U_MSSL_BAR ?? false))
                {
                    for (int i = 0; i < oBPartner.BPWithholdingTax.Count; i++)
                    {
                        oBPartner.BPWithholdingTax.SetCurrentLine(i);
                        if (oBPartner.BPWithholdingTax.WTCode == retCode)
                        {
                            already = true;
                        }
                    }

                    if (!already)
                    {
                        if (string.IsNullOrEmpty(firstWTCode)) firstWTCode = retCode;

                        oBPartner.BPWithholdingTax.WTCode = retCode;
                        oBPartner.BPWithholdingTax.Add();

                        if (oBPartner.Update() != 0)
                        {
                            cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                            errorMessage = $"[MigrarInformesDeGasto][DI.API.Exception] (UpdateBusinessPartner) :: [{errorCode}] {errorMessage}";

                            activity = new ServiceActivity()
                            {
                                IdCompany = company.Id,
                                ActivityType = (int)ActivityTypeEnum.Error,
                                ObjectType = (int)ActivityObjectTypeEnum.Socio_de_negocio,
                                ObjectSubType = -1,
                                ObjectID = bPartner.Id,
                                ActivityCode = errorCode.ToString(),
                                ActivityMessage = errorMessage
                            };

                            throw new System.Exception(errorMessage);
                        }
                    }
                }
            }

            return bPartner;
        }

        private string GetClientCurrency(Company company, string cardCode, string orderCode)
        {
            //Cambio solicitado por Karina el 01/07/2020
            if (company.DBType == (int)BoDataServerTypes.dst_HANADB)
            {
                var result = new ChargeDetXS().GetChargeDet(company.SAPdbName, cardCode, orderCode);

                if (result == null || result.data == null || result.data.Length == 0)
                {
                    throw new System.Exception($"[XSEngine.Exception](GetPeriodsCategory) No se ha obtenido ningún cliente con las siguientes características: database={company.SAPdbName}&orderCode={orderCode}&cardCode={cardCode}");
                }

                string acct = (from g in result.data
                               select g.U_MSS_MNPC).FirstOrDefault();

                return string.IsNullOrEmpty(acct) ? null : acct;
            }
            else
            {
                //string url = SICER.COMMON.UriColl.ASL.aODataSAPApi.GetUriBaseAddress_oDATA().AbsoluteUri;
                string url = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData");
                //url += "/BusinessPartner/"+ cardCode + "?$select=U_MSS_MNPC";
                url += $"/DetalleEncargo?$select=U_MSS_MNPC&$filter=Code eq '{cardCode}' and U_MSS_NUEN eq '{orderCode}'";

                var config = JObject.Parse(Libreria.Helpers.ApiHelper.Get(url));
                var data = (string)config["value"][0]["U_MSS_MNPC"];

                return string.IsNullOrEmpty(data) ? null : data;
            }
        }

        private bool GetLocalizationConfig(Company company, string field)
        {
            string methodName = "MigrarInformesDeGasto/GetLocalizationConfig";
            string result;
            bool ActPurchProration = company.ActPurchProration;
            try
            {
                if (company.IsMSSLocalization)
                {
                    if (company.DBType == (int)BoDataServerTypes.dst_HANADB)
                    {
                        result = new LocalizationXS().GetSpecificConfig(company.SAPdbName, field);
                    }
                    else
                    {
                        //string url = SICER.COMMON.UriColl.ASL.aODataSAPApi.GetUriBaseAddress_oDATA().AbsoluteUri;
                        string url = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData");

                        url += $"/{company.SAPdbName}/Localization?$select=" + field;

                        var config = JObject.Parse(ApiHelper.Get(url));
                        result = (string)config["value"][0][field];
                    }

                    ActPurchProration = result == "Y";
                }
            }
            catch (Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                //throw new Exception("Error en método GetLocalizationConfig: " + ex.Message);
            }
            return ActPurchProration;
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
                    //changeDate = oRecordset.Fields.Item("PeriodStat").Value.ToString() != "C";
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

        #endregion
        internal class SvrException
        {
            public string Capa { get; set; }
            public string Codigo { get; set; }
            public string Descripcion { get; set; }
        }

    }
}
