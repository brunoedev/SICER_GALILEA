using Newtonsoft.Json;
using RestSharp;
using SICER.COMMON.Models;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.Domains;
using SICER.COMMON.SAP.ServiceLayer.Dao;
using SICER.COMMON.SAP.ServiceLayer.Domains;
using SICER.COMMON.SAP.ServiceLayer.Domains.CreditNotesList;
using SICER.COMMON.SAP.ServiceLayer.Domains.PurchaseInvoicesList;
using SICER.COMMON.SAP.ServiceLayer.Exception;
using SICER.COMMON.SAP.XSEngine.Domains;
using SICER.COMMON.SAP.XSEngine.Exception;
using SICER.COMMON.SAP.XSEngine.XsMethods;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Script.Serialization;
using SICER.COMMON.Enums.Others;
using SICER.COMMON.Dao;
using log4net;
using System.Reflection;
using SICER.EXT.TOSAP.Herramientas;

namespace SICER.EXT.TOSAP.Procesos
{
    class MigrarReportesDeGasto_withSL
    {
        static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public MigrarReportesDeGasto_withSL()
        {
            Currency mainCurr;
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    mainCurr = CurrencyDAO.GetMainCurrency(company.Id);
                    //mainCurr = null;
                    if (mainCurr == null)
                    {
                        WriteLine("[MigrarReportesDeGasto][System.Exception] Message: No se ha especificado la moneda principal de la compañía '" + company.CompanyName + "'. Operación cancelada.");
                        continue;
                    }

                    using (var cnn = new ServiceLayerConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw))
                    {
                        ProcessExpenseReportInSAP(cnn, company, mainCurr);                        
                    }
                }
            }
            catch (System.Exception ex)
            {
                WriteLine("[MigrarReportesDeGasto][System.Exception] Message: " + ex.Message);
            }
            //finally
            //{
            //    WriteLine("[MigrarReportesDeGasto] Operación finalizada.");
            //}
        }

        private void ProcessExpenseReportInSAP(ServiceLayerConnection cnn, Company company, Currency mainCurr)
        {
            JavaScriptSerializer js;
            IRestResponse iResponse;
            User requestUser;
            FundTransac fundTransacReturn;
            FundTransac fundTransacExpReport;

            PurchaseInvoices purchaseInvoice;
            VendorPayments vendorPayment;

            Policy policy;
            Fund fund;
            List<ExpReport> expReportList;
            List<Expense> expenseList;
            ExpReport expReport;
            Expense expense;
            DateTime dateTimeNow = DateTime.Today;
            try
            {
                expReportList = ExpReportDAO.GetExpReports(idCompany: company.Id, status: (int)ExpReportStatusEnums.Cerrado);
                expReportList = (from l in expReportList
                                 where l.IsIntegrated == false
                                 select l).ToList();

                foreach (var r in expReportList)
                {
                    expReport = r;
                    // Obtenemos el usuario solicitante , considerando que quien envia (solicita la revisión) el informe, puede ser diferente de quien crea el mismo
                    requestUser = UserDAO.GetUserById(expReport.IdRequestUser);
                    if (requestUser == null)
                    {
                        WriteLine("[MigrarReportesDeGasto] No se ha identificado al usuario solicitante en el informe de gastos N° " + expReport.Id);
                        continue;
                    }
                    policy = PolicyDAO.GetPolicyById(expReport.IdPolicy);
                    if (requestUser == null)
                    {
                        WriteLine("[MigrarReportesDeGasto] No se ha identificado la política asociada al informe de gastos N° " + expReport.Id);
                        continue;
                    }
                    expenseList = ExpenseDAO.GetExpensesByIdExpReport(expReport.Id, (int)ExpenseStatusEnum.Aprobado);
                    expenseList = (from l in expenseList
                                   where l.IsIntegrated == false
                                   select l).ToList();
                    
                    if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo)
                    {
                        if (expReport.IdFund.HasValue)
                        {
                            fund = FundDAO.GetFundById(expReport.IdFund.Value);

                            // Creamos un pago recibido / cuenta por pagar en caso corresponda utilizando el servicio correspondiente (FundMService).
                            if (expReport.TransAmnt > 0)
                            {
                                // Creamos un objeto transacción por el concepto de la devolución o "vuelto"
                                fundTransacReturn = new FundTransac()
                                {
                                    IdCompany = expReport.IdCompany,
                                    IdFund = expReport.IdFund.Value,
                                    AccountCode = expReport.AccountCode,
                                    TransDate = expReport.TransDate,
                                    TransCurr = expReport.TransCurr,
                                    TransRate = expReport.TransRate,
                                    PaymentMethod = expReport.PaymentMethod,
                                    OperationCode = expReport.OperationCode,
                                    TransAmnt = expReport.TransAmnt,
                                    FCTransAmnt = expReport.FCTransAmnt,
                                };

                                // Dependiendo del importe del reporte y el importe del fondo, determinamos si es un vuelto una devolución (por exceso) 
                                if (expReport.ReportTotal <= fund.FundAmnt)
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
                                    fundTransacReturn.TransSubType = (int)FundTransSubTypeEnum.Ninguno;
                                    fundTransacReturn.Debit = expReport.TransAmnt;
                                    fundTransacReturn.Credit = 0;
                                    fundTransacReturn.FCDebit = expReport.FCTransAmnt;
                                    fundTransacReturn.FCCredit = 0;
                                }

                                fundTransacReturn = FundTransacDAO.RegistrerFundTransac(fundTransacReturn);

                                expReport.IsIntegrated = true;
                                expReport.IntegrationCode = fundTransacReturn.PaymentDocEntry.ToString();
                                expReport.IntegrationDate = fundTransacReturn.IntegrationDate;
                            }

                            // Procesamos los gastos de la rendición de fondos:

                            MigrateApprovedExpensesToSAP(company, expReport, mainCurr, policy, requestUser, out decimal reportTotal); // Se utiliza este nuevo reportTotal porque solo se contabilizan los gastos aprobados

                            // Si el proceso anterior es correcto:
                            decimal reportTotalFC = ConvertToForeignCurr(reportTotal, expReport.TransRate);
                            fundTransacExpReport = new FundTransac()
                            {
                                IdCompany = expReport.IdCompany,
                                IdFund = expReport.IdFund.Value,
                                AccountCode = null,
                                TransDate = dateTimeNow,
                                TransCurr = expReport.Currency,
                                TransRate = expReport.TransRate, //(Revisar)
                                TransType = (int)FundTransTypeEnum.Cargo,
                                PaymentMethod = (int)FundTransPaymentMethodEnum.Ninguno,
                                OperationCode = null,
                                Debit = 0,
                                Credit = reportTotal,
                                FCDebit = 0,
                                FCCredit = reportTotalFC,
                                TransAmnt = expReport.Currency == mainCurr.CurrCode ? reportTotal : 0,
                                FCTransAmnt = expReport.Currency == mainCurr.CurrCode ? 0 : reportTotalFC,
                            };

                            FundTransacDAO.RegistrerFundTransac(fundTransacExpReport);
                        }
                        else
                        {
                            WriteLine("[MigrarReportesDeGasto] No se ha identificado un Id de fondo correspondiente al informe de gastos N° " + expReport.Id);
                            continue;
                        }
                    }
                    else if (expReport.Type == (int)ExpReportTypeEnums.Reembolso_de_gastos) // Es Reembolso de gastos -> Registrar pago efectuado o cuenta por pagar según corresponda ()
                    {
                        if (expReport.TransAmnt > 0)
                        {
                            if (company.ActPaymntAssess)
                            {
                                //Cuenta por pagar (Factura de proveedor)
                                var documentLine = new DocumentLines()
                                {
                                    Price = expReport.TransAmnt,
                                    Currency = expReport.TransCurr,
                                    Rate = expReport.TransCurr == mainCurr.CurrCode ? 0 : (expReport.TransRate.HasValue ? 0 : expReport.TransRate.Value),
                                    TaxCode = company.DefTaxCode,
                                    PriceAfterVAT = expReport.TransAmnt,
                                    LineTotal = expReport.TransAmnt,
                                    //Quantity = 0,
                                    AccountCode = policy.AcctCode // --> Debe ser "No asociada"
                                };
                                var documentInstallments = new DocumentInstallments()
                                {
                                    DueDate = expReport.TransDate,
                                    Percentage = 100,
                                    Total = expReport.TransAmnt,
                                    DunningLevel = 0,
                                    TotalFC = expReport.TransCurr == mainCurr.CurrCode ? null : expReport.TransAmnt.ToString(),
                                    PaymentOrdered = "tNO",
                                };
                                purchaseInvoice = new PurchaseInvoices()
                                {
                                    CardCode = requestUser.EmployCod,
                                    DocDate = expReport.TransDate,
                                    DocDueDate = expReport.TransDate,
                                    TaxDate = expReport.TransDate,
                                    DocCurrency = expReport.TransCurr,
                                    DocType = "dDocument_Service",
                                    DocRate = expReport.TransRate.HasValue ? expReport.TransRate.Value : 1,
                                    DocTotal = expReport.TransAmnt,
                                    U_MSS_ORPT = "S",
                                    DocumentLines = new List<DocumentLines>() {
                                    documentLine
                                },
                                };

                                iResponse = new PurchaseInvoiceDAO(cnn).CreatePurchaseInvoice(purchaseInvoice);
                                if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                                {
                                    //throw new WebFaultException<ExpenseException>(
                                    //  new ExpenseException()
                                    //  {
                                    //      Codigo = "-995",
                                    //      Descripcion = "[ServiceLayer.Exception] (CreatePurchaseInvoice) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage,

                                    //  }, HttpStatusCode.InternalServerError);
                                    
                                    WriteLine("[ServiceLayer.Exception] (CreatePurchaseInvoice) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);
                                    continue;
                                }
                                else
                                {
                                    js = new JavaScriptSerializer();
                                    purchaseInvoice = js.Deserialize<PurchaseInvoices>(iResponse.Content);

                                    expReport.IsIntegrated = true;
                                    expReport.IntegrationDate = DateTime.Today;
                                    expReport.IntegrationCode = purchaseInvoice.DocEntry.ToString();
                                }
                            }
                            else
                            {
                                // Pago a cuenta (Pago efectuado)
                                vendorPayment = new VendorPayments()
                                {
                                    CardCode = requestUser.EmployCod,
                                    DocType = "rSupplier",
                                    //DocTypte = "rSupplier",
                                    DocCurrency = expReport.TransCurr,
                                    DocDate = expReport.TransDate,
                                    TaxDate = expReport.TransDate,
                                    DueDate = expReport.TransDate,
                                    TransferAccount = expReport.AccountCode,
                                    TransferSum = expReport.TransCurr == mainCurr.CurrCode ? expReport.TransAmnt : expReport.FCTransAmnt,
                                    TransferDate = expReport.TransDate,
                                    TransferReference = expReport.OperationCode,
                                    DocRate = mainCurr.CurrCode == expReport.TransCurr ? 0 : (expReport.TransRate.HasValue ? 0 : expReport.TransRate.Value),
                                    Remarks = expReport.Comment,
                                    JournalRemarks = expReport.Comment,
                                    ControlAccount = policy.AcctCode,
                                };
                                iResponse = new VendorPaymentDAO(cnn).CreateVendorPayment(vendorPayment);
                                if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                                {
                                    //throw new WebFaultException<ExpenseException>(
                                    //   new ExpenseException()
                                    //   {
                                    //       Codigo = "-993",
                                    //       Descripcion = "[ServiceLayer.Exception] (CreateVendorPayment) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage,

                                    //   }, HttpStatusCode.InternalServerError);
                                    WriteLine("[ServiceLayer.Exception] (CreatePurchaseInvoice) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);
                                    continue;
                                }
                                else
                                {
                                    js = new JavaScriptSerializer();
                                    vendorPayment = js.Deserialize<VendorPayments>(iResponse.Content);

                                    expReport.IsIntegrated = true;
                                    expReport.IntegrationDate = DateTime.Today;
                                    expReport.IntegrationCode = vendorPayment.DocEntry.ToString();
                                    expReport.PaymentDocEntry = vendorPayment.DocEntry.ToString();
                                }
                            }
                        }
                        else
                        {
                            WriteLine("No se ha especificado el importe total de la transacción por el reembolso de gastos.");
                            continue;
                        }

                        // Procesamos los gastos del reembolso de gastos:

                        MigrateApprovedExpensesToSAP(company, expReport, mainCurr, policy, requestUser, out decimal reportTotal);
                    }
                    else
                    {
                        WriteLine("[MigrarReportesDeGasto] Tipo de informe de gastos no implementado. Informe N° " + expReport.Id);
                        continue;
                    }             
                }
            }
            catch (System.Exception ex)
            {
                WriteLine("[MigrarReportesDeGasto][System.Exception] (ControlDeNotaDeCrédito) Message: " + ex.Message);
            }
            //finally
            //{
            //    WriteLine("[MigrarReportesDeGasto] Operación finalizada.");
            //}
        }

        private void MigrateApprovedExpensesToSAP(ServiceLayerConnection cnn, Company company, ExpReport expReport, Currency mainCurr, Policy policy, User requestUser, out decimal reportTotal)
        {
            Category category;
            BPartner bPartner;
            TpFundTransac tpFundTransac;
            reportTotal = 0;
            IRestResponse iResponse;
            PurchaseInvoices purchaseInvoice;
            DocumentLines documentLine;
            FundTransac fundTransac;
            JavaScriptSerializer js;
            // Obtenemos SOLO los gastos aprobados del informe de gastos
            List<Expense> expenses = ExpenseDAO.GetExpensesByIdExpReport(expReport.Id, (int)ExpenseStatusEnum.Aprobado);

            foreach (var expense in expenses)
            {
                if (!expense.IsIntegrated)
                {
                    category = expense.Category ?? CategoryDAO.GetCategoryById(expense.IdCategory, true);

                    switch ((ExpenseDocSubTypeEnum)expense.DocSubType)
                    {
                        case ExpenseDocSubTypeEnum.Registro_de_compras:
                            bPartner = expense.BPartner ?? BPartnerDAO.GetBPartnerById(expense.IdBPartner.Value); // A estas alturas del proceso, el SN ya debería estar creado en la BD de SICER

                            if (!bPartner.IsIntegrated)
                            {
                                bPartner = CreateBusinessPartnerInSAP(bPartner, cnn);
                            }

                            documentLine = new DocumentLines()
                            {
                                Price = expense.Currency == mainCurr.CurrCode ? expense.NetAmount : expense.NetAmountFC,
                                Currency = expense.Currency,
                                Rate = expense.Currency == mainCurr.CurrCode ? 0 : (expense.ExchRate.HasValue ? 0 : expense.ExchRate.Value),
                                TaxCode = expense.TaxCode,
                                NetTaxAmount = expense.TaxAmount.HasValue ? expense.TaxAmount.Value : 0,
                                NetTaxAmountFC = expense.TaxAmountFC.HasValue ? expense.TaxAmount.Value : 0,
                                CostingCode = expense.CostCntr1,
                                CostingCode2 = expense.CostCntr2,
                                CostingCode3 = expense.CostCntr3,
                                CostingCode4 = expense.CostCntr4,
                                CostingCode5 = expense.CostCntr5,
                                //Quantity = 0,
                                AccountCode = category.AcctCode // --> Debe ser "No asociada"
                            };
                            purchaseInvoice = new PurchaseInvoices()
                            {
                                CardCode = bPartner.CardCode,
                                DocDate = expense.DocDate,
                                DocDueDate = expense.DocDate,
                                TaxDate = expense.DocDate,
                                DocCurrency = expense.Currency,
                                DocType = "dDocument_Service",
                                U_MSS_ORPT = "S",
                                DocRate = expense.ExchRate.HasValue ? expense.ExchRate.Value : 1,
                                DocTotal = expense.Currency == mainCurr.CurrCode ? expense.NetAmount : expense.NetAmountFC,
                                FolioPrefixString = expense.FolioPref,
                                FolioNumber = int.Parse(string.IsNullOrEmpty(expense.FolioNum) ? "0" : expense.FolioNum),
                                Comments = expense.Comments,
                                DocumentLines = new List<DocumentLines>() {
                                        documentLine
                                    },
                            };

                            break;
                        case ExpenseDocSubTypeEnum.Gasto_directo:
                            documentLine = new DocumentLines()
                            {
                                Price = expense.Currency == mainCurr.CurrCode ? expense.NetAmount : expense.NetAmountFC,
                                Currency = expense.Currency,
                                Rate = expense.Currency == mainCurr.CurrCode ? 0 : (expense.ExchRate.HasValue ? 0 : expense.ExchRate.Value),
                                TaxCode = "IGV_EXE",
                                //NetTaxAmount = expense.TaxAmount.HasValue ? expense.TaxAmount.Value : 0,
                                //NetTaxAmountFC = expense.TaxAmountFC.HasValue ? expense.TaxAmount.Value : 0,
                                CostingCode = expense.CostCntr1,
                                CostingCode2 = expense.CostCntr2,
                                CostingCode3 = expense.CostCntr3,
                                CostingCode4 = expense.CostCntr4,
                                CostingCode5 = expense.CostCntr5,
                                //Quantity = 0,
                                AccountCode = category.AcctCode // --> Debe ser "No asociada"
                            };
                            purchaseInvoice = new PurchaseInvoices()
                            {
                                CardCode = requestUser.EmployCod,
                                DocDate = expense.DocDate,
                                DocDueDate = expense.DocDate,
                                TaxDate = expense.DocDate,
                                DocCurrency = expense.Currency,
                                DocType = "dDocument_Service",
                                U_MSS_ORPT = "S",
                                DocRate = expense.ExchRate.HasValue ? expense.ExchRate.Value : 1,
                                DocTotal = expense.Currency == mainCurr.CurrCode ? expense.NetAmount : expense.NetAmountFC,
                                FolioPrefixString = expense.FolioPref,
                                FolioNumber = int.Parse(string.IsNullOrEmpty(expense.FolioNum) ? "0" : expense.FolioNum),
                                Comments = expense.Comments,
                                DocumentLines = new List<DocumentLines>() {
                                        documentLine
                                    },
                            };
                            break;
                        case ExpenseDocSubTypeEnum.Reembolso_a_cliente:
                            documentLine = new DocumentLines()
                            {
                                Price = expense.Currency == mainCurr.CurrCode ? expense.NetAmount : expense.NetAmountFC,
                                Currency = expense.Currency,
                                Rate = expense.Currency == mainCurr.CurrCode ? 0 : (expense.ExchRate.HasValue ? 0 : expense.ExchRate.Value),
                                TaxCode = "IGV_EXE",
                                //NetTaxAmount = expense.TaxAmount.HasValue ? expense.TaxAmount.Value : 0,
                                //NetTaxAmountFC = expense.TaxAmountFC.HasValue ? expense.TaxAmount.Value : 0,
                                CostingCode = expense.CostCntr1,
                                CostingCode2 = expense.CostCntr2,
                                CostingCode3 = expense.CostCntr3,
                                CostingCode4 = expense.CostCntr4,
                                CostingCode5 = expense.CostCntr5,
                                //Quantity = 0,
                                AccountCode = expense.IdTpFund.HasValue ? policy.BridgeAccount : category.AcctCode // --> Debe ser "No asociada"
                            };
                            purchaseInvoice = new PurchaseInvoices()
                            {
                                CardCode = requestUser.EmployCod,
                                DocDate = expense.DocDate,
                                DocDueDate = expense.DocDate,
                                TaxDate = expense.DocDate,
                                DocCurrency = expense.Currency,
                                DocType = "dDocument_Service",
                                DocRate = expense.ExchRate.HasValue ? expense.ExchRate.Value : 1,
                                DocTotal = expense.Currency == mainCurr.CurrCode ? expense.NetAmount : expense.NetAmountFC,
                                FolioPrefixString = expense.FolioPref,
                                FolioNumber = int.Parse(string.IsNullOrEmpty(expense.FolioNum) ? "0" : expense.FolioNum),
                                Comments = expense.Comments,
                                DocumentLines = new List<DocumentLines>() {
                                        documentLine
                                    },
                            };

                            if (expense.IdTpFund.HasValue) // Creamos el asiento que aplica al fondo del cliente y reduce el saldo comprometido
                            {
                                tpFundTransac = new TpFundTransac()
                                {
                                    IdCompany = expense.IdCompany,
                                    IdTpFund = expense.IdTpFund.Value,
                                    AccountCode = policy.BridgeAccount,
                                    TransCurr = expense.Currency,
                                    TransDate = expense.DocDate,
                                    TransRate = expense.ExchRate,
                                    TransType = (int)TpFundTransTypeEnum.Cargo,
                                    PaymentMethod = (int)TpFundTransPaymentMethodEnum.Ninguno,
                                    OperationCode = expense.FolioPref + "-" + expense.FolioNum,
                                    Debit = 0,
                                    Credit = expense.DocTotal,
                                    FCDebit = 0,
                                    FCCredit = expense.DocTotalFC,
                                    TransAmnt = expense.DocTotal,
                                    FCTransAmnt = expense.DocTotalFC,
                                    Comment = expense.FolioPref + "-" + expense.FolioNum,
                                    IsIntegrated = false,
                                    IsDeleted = false,
                                };

                                try
                                {
                                    tpFundTransac = TpFundTransacDAO.RegisterTpFundTransac(tpFundTransac);
                                }
                                catch (WebException we)
                                {
                                    HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                                    StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                                    js = new JavaScriptSerializer();
                                    FundException error = js.Deserialize<FundException>(reader.ReadToEnd());

                                    throw new WebFaultException<ExpenseException>(
                                         new ExpenseException()
                                         {
                                             Codigo = error.Codigo,
                                             Descripcion = error.Descripcion,
                                             Capa = error.Capa
                                         }, httpStCode);
                                }
                            }

                            break;
                        default:
                            throw new WebFaultException<ExpenseException>(
                                 new ExpenseException()
                                 {
                                     Codigo = "-43",
                                     Descripcion = "Subtipo de gasto no implementado.",

                                 }, HttpStatusCode.InternalServerError);

                    }

                    iResponse = new PurchaseInvoiceDAO(cnn).CreatePurchaseInvoice(purchaseInvoice);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                    {
                        throw new WebFaultException<ExpenseException>(
                          new ExpenseException()
                          {
                              Codigo = "-995",
                              Descripcion = "[ServiceLayer.Exception] (CreatePurchaseInvoice) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage,

                          }, HttpStatusCode.InternalServerError);
                    }
                    else
                    {
                        js = new JavaScriptSerializer();
                        purchaseInvoice = js.Deserialize<PurchaseInvoices>(iResponse.Content);

                        expense.IsIntegrated = true;
                        expense.IntegrationDate = DateTime.Today;
                        expense.IntegrationCode = purchaseInvoice.DocEntry.ToString();

                        ExpenseDAO.UpdateExpense(expense);
                    }

                    // Creamos el asiento que aplica al fondo (caja chica, entrega a rendir, vale provisional)
                    if (expReport.IdFund.HasValue)
                    {
                        fundTransac = new FundTransac()
                        {
                            IdCompany = expense.IdCompany,
                            IdFund = expReport.IdFund.Value,
                            AccountCode = purchaseInvoice.ControlAccount,
                            TransCurr = expense.Currency,
                            TransDate = expense.DocDate,
                            TransRate = expense.ExchRate,
                            TransType = (int)FundTransTypeEnum.Cargo,
                            PaymentMethod = (int)FundTransPaymentMethodEnum.Ninguno,
                            OperationCode = purchaseInvoice.DocEntry.ToString(),
                            Debit = expense.DocTotal,
                            Credit = 0,
                            FCDebit = expense.DocTotalFC,
                            FCCredit = 0,
                            TransAmnt = expense.DocTotal,
                            FCTransAmnt = expense.DocTotalFC,
                            Comment = purchaseInvoice.CardCode,
                            IsIntegrated = false,
                            IsDeleted = false,
                        };

                        try
                        {
                            fundTransac = FundTransacDAO.RegistrerFundTransac(fundTransac);
                        }
                        catch (WebException we)
                        {
                            HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                            StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                            js = new JavaScriptSerializer();
                            FundException error = js.Deserialize<FundException>(reader.ReadToEnd());

                            throw new WebFaultException<ExpenseException>(
                                 new ExpenseException()
                                 {
                                     Codigo = error.Codigo,
                                     Descripcion = error.Descripcion,
                                     Capa = error.Capa
                                 }, httpStCode);
                        }
                    }
                }

                reportTotal += expense.DocTotal;
            }
        }

        private static BPartner CreateBusinessPartnerInSAP(BPartner bPartner, ServiceLayerConnection slc)
        {
            IRestResponse iResponse;
            JavaScriptSerializer js;
            iResponse = new BusinessPartnerDAO(slc).CreateBusinessPartner(new BusinessPartners()
            {
                CardCode = bPartner.CardCode,
                CardName = bPartner.CardName,
                CardType = bPartner.CardType == "S" ? "cSupplier" : "cCustomer",
                FederalTaxID = bPartner.LicTradNum,
                U_MSSL_BEC = bPartner.U_MSSL_BEC.HasValue ? (bPartner.U_MSSL_BEC.Value == true ? "1" : "2") : "1",
                U_MSSL_BCC = bPartner.U_MSSL_BCC.HasValue ? (bPartner.U_MSSL_BCC.Value == true ? "1" : "2") : "1",
                U_MSSL_BCD = bPartner.U_MSSL_BCC.HasValue ? (bPartner.U_MSSL_BCC.Value == true ? "1" : "2") : "1",
            });
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                throw new Exception(
                  "[ServiceLayer.Exception] (CreateBusinessPartner) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage); 
            }
            else
            {
                js = new JavaScriptSerializer();
                var businessPartners = js.Deserialize<BusinessPartners>(iResponse.Content);

                bPartner.IsIntegrated = true;
                bPartner.IntegrationDate = DateTime.Today;
                bPartner.CardCode = businessPartners.CardCode;
                bPartner = BPartnerDAO.UpdateBPartner(bPartner);
            }

            return bPartner;
        }

        private decimal ConvertToForeignCurr(decimal? v, decimal? transRate)
        {
            return v.GetValueOrDefault(0) / transRate.GetValueOrDefault(1);
        }

        private void WriteLine(string message)
        {
            Console.WriteLine(message);
            log.Info(message);
        }
    }
}
