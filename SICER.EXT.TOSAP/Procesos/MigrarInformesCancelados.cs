using RestSharp;
using SICER.EXT.TOSAP.Herramientas;
using SICER.EXT.TOSAP.Libreria.Dao;
using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.Enums.Domains;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Dao;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Exception;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace SICER.EXT.TOSAP.Procesos
{
    class MigrarInformesCancelados : Useful
    {
        private string msg;
        //static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public MigrarInformesCancelados()
        {
            string methodName = "MigrarInformesCancelados/MigrarInformesCancelados";
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();
                foreach (var company in companies)
                {
                    List<Expense> expenses = ExpenseDAO.GetCanceledExpensesToSAP(company.Id);
                    List<ExpReport> expReports = ExpReportDAO.GetCanceledExpReportsToSAP(company.Id);
                    if ((expenses == null || expenses.Count <= 0) & (expReports == null || expReports.Count <= 0)) continue;

                    if (company.DBType == (int)SAPbobsCOM.BoDataServerTypes.dst_HANADB) // With ServiceLayer
                    {
                        using (var cnn = new ServiceLayerConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw))
                        {
                            ProcessCanceledExpensesInSAP(cnn, company, expenses);
                            ProcessCanceledExpReportInSAP(cnn, company, expReports);
                        }
                        ;
                    }
                    else
                    {
                        // TODO: MigrarInformesCancelados DI API
                    }
                }
            }
            catch (Exception ex)
            {
                msg = "[MigrarGastosCancelados][System.Exception] Message: " + ex.Message;

                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                Environment.MachineName, string.Empty);
            }
        }

        private void ProcessCanceledExpReportInSAP(ServiceLayerConnection cnn, Company company, List<ExpReport> expReports)
        {
            string methodName = "MigrarInformesCancelados/ProcessCanceledExpReportInSAP";
            ExpReport expReport;
            ServiceActivity activity = null;
            List<FundTransac> fundTransacs;
            FundTransac fundTransac;
            List<FundTransacDet> fundTransacDet;
            foreach (var er in expReports)
            {
                expReport = null;
                activity = null;
                fundTransacs = null;
                fundTransac = null;
                fundTransacDet = null;
                try
                {
                    expReport = er;

                    if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo)
                    {
                        fundTransacs = FundTransacDAO.GetCanceledFundTransac(idCompany: company.Id, idFund: expReport.IdFund.Value.ToString());

                        var expTransacList = (from ft in fundTransacs
                                              where (ft.IdExpense ?? 0) == 0
                                              && (ft.IdExpReport ?? 0) == expReport.Id
                                              select ft).ToList();

                        if (expTransacList == null || expTransacList.Count == 0)
                        {
                            msg = $"No se ha podido identificar la transacción en el fondo N° {expReport.IdFund.Value} correspondiente al informe de gasto N° {expReport.Id}";

                            throw new Exception(msg);
                        }
                        else
                        {
                            fundTransac = expTransacList.FirstOrDefault(); // Procesamos solo uno porque en teoría solo debería haber una sola transacción que haga referencia a ese documento

                            if (fundTransac.IsIntegrated)
                            {
                                fundTransacDet = FundTransacDAO.GetFundTransacDetails(idFundTransac: fundTransac.Id.ToString());
                                foreach (var item in fundTransacDet.OrderBy(x => x.IntegrationType))
                                {
                                    switch ((FundTransDetIntegrationTypeEnum)item.IntegrationType)
                                    {
                                        case FundTransDetIntegrationTypeEnum.Pago_efectuado:
                                            CancelarPagoEfectuado(cnn, int.Parse(item.IntegrationCode));
                                            break;
                                        case FundTransDetIntegrationTypeEnum.Pago_recibido:
                                            CancelarPagoRecibido(cnn, int.Parse(item.IntegrationCode));
                                            break;
                                        case FundTransDetIntegrationTypeEnum.Registro_en_el_diario:
                                            CancelarAsiento(cnn, int.Parse(item.IntegrationCode));
                                            break;
                                        case FundTransDetIntegrationTypeEnum.Factura_de_proveedor:
                                            CancelarFacturaDeProveedor(cnn, int.Parse(item.IntegrationCode));
                                            break;
                                        case FundTransDetIntegrationTypeEnum.Nota_de_crédito_de_clientes:

                                        default:
                                            break;
                                    }
                                }
                            }
                        }
                    }
                    else /*if (expReport.Type == (int)ExpReportTypeEnums.Reembolso_de_gastos)*/
                    {
                        switch ((ExpReportIntegrationTypeEnum)expReport.IntegrationType)
                        {
                            case ExpReportIntegrationTypeEnum.Pago_efectuado:
                                CancelarPagoEfectuado(cnn, int.Parse(expReport.IntegrationCode));
                                break;
                            case ExpReportIntegrationTypeEnum.Pago_recibido:
                                CancelarPagoRecibido(cnn, int.Parse(expReport.IntegrationCode));
                                break;
                            case ExpReportIntegrationTypeEnum.Registro_en_el_diario:
                                CancelarAsiento(cnn, int.Parse(expReport.IntegrationCode));
                                break;
                            case ExpReportIntegrationTypeEnum.Factura_de_proveedor:
                                CancelarFacturaDeProveedor(cnn, int.Parse(expReport.IntegrationCode));
                                break;
                            case ExpReportIntegrationTypeEnum.Nota_de_crédito_de_clientes:

                            default:
                                break;
                        }
                    }

                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Éxito,
                        ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                        ObjectSubType = expReport.Type,
                        ObjectID = expReport.Id,
                        ActivityCode = "0",
                        ActivityMessage = "Se ha realizado la cancelación del informe de gasto en SAP exitosamente.",
                        IsHidden = true,
                    };
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);

                    Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);

                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Informe_de_gastos,
                        ObjectSubType = expReport.Type,
                        ObjectID = expReport.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = ex.Message
                    };
                }
                finally
                {
                    if (activity != null) ActivityDAO.CreateActivity(activity);
                }
            }
        }

        private void ProcessCanceledExpensesInSAP(ServiceLayerConnection cnn, Company company, List<Expense> expenses)
        {
            string methodName = "MigrarInformesCancelados/ProcessCanceledExpensesInSAP";
            Expense expense;
            ExpReport expReport;
            List<FundTransac> fundTransacs;
            List<FundTransacDet> fundTransacDet;
            FundTransac fundTransac;
            ServiceActivity activity = null;

            foreach (var e in expenses)
            {
                expense = null;
                expReport = null;
                fundTransacs = null;
                fundTransac = null;
                activity = null;
                try
                {
                    expense = e;
                    if ((expense.IdExpReport ?? 0) != 0)
                    {
                        expReport = ExpReportDAO.GetExpReportById(expense.IdExpReport.Value, true);

                        if (expReport.Type == (int)ExpReportTypeEnums.Rendición_de_fondo)
                        {
                            fundTransacs = FundTransacDAO.GetCanceledFundTransac(idCompany: company.Id, idFund: expReport.IdFund.Value.ToString());

                            var expTransacList = (from ft in fundTransacs
                                                  where (ft.IdExpense ?? 0) == expense.Id
                                                  select ft).ToList();

                            if (expTransacList == null || expTransacList.Count == 0)
                            {
                                msg = $"No se ha podido identificar la transacción en el fondo N° {expReport.IdFund.Value} correspondiente al gasto N° {expense.Id}";
                                throw new Exception(msg);
                            }
                            else
                            {
                                fundTransac = expTransacList.FirstOrDefault(); // Procesamos solo uno porque en teoría solo debería haber una sola transacción que haga referencia a ese documento

                                if (fundTransac.IsIntegrated)
                                {
                                    fundTransacDet = FundTransacDAO.GetFundTransacDetails(idFundTransac: fundTransac.Id.ToString());
                                    foreach (var item in fundTransacDet.OrderBy(x => x.IntegrationType))
                                    {
                                        switch ((FundTransDetIntegrationTypeEnum)item.IntegrationType)
                                        {
                                            case FundTransDetIntegrationTypeEnum.Pago_efectuado:
                                                CancelarPagoEfectuado(cnn, int.Parse(item.IntegrationCode));
                                                break;
                                            case FundTransDetIntegrationTypeEnum.Pago_recibido:
                                                CancelarPagoRecibido(cnn, int.Parse(item.IntegrationCode));
                                                break;
                                            case FundTransDetIntegrationTypeEnum.Registro_en_el_diario:
                                                CancelarAsiento(cnn, int.Parse(item.IntegrationCode));
                                                break;
                                            case FundTransDetIntegrationTypeEnum.Factura_de_proveedor:
                                                CancelarFacturaDeProveedor(cnn, int.Parse(item.IntegrationCode));
                                                break;
                                            case FundTransDetIntegrationTypeEnum.Nota_de_crédito_de_clientes:
                                            default:
                                                break;
                                        }
                                    }
                                }

                                //FundTransacDAO.DeleteFundTransac(fundTransac); // Cuando se cancela / elimina un gasto, esto ya se replica en los demás objetos relacionados
                            }
                        }
                    }
                    switch ((ExpenseIntegrationTypeEnum)expense.IntegrationType)
                    {
                        case ExpenseIntegrationTypeEnum.Factura_de_proveedor:
                            CancelarFacturaDeProveedor(cnn, int.Parse(expense.IntegrationCode));
                            break;
                        case ExpenseIntegrationTypeEnum.Registro_en_el_diario:
                            CancelarAsiento(cnn, int.Parse(expense.IntegrationCode));
                            break;
                        case ExpenseIntegrationTypeEnum.Nota_de_crédito_de_clientes:
                        case ExpenseIntegrationTypeEnum.Pago_efectuado:
                        case ExpenseIntegrationTypeEnum.Pago_recibido:
                        default:
                            break;
                    }

                    //expense.IsIntegrated = false;
                    //ExpenseDAO.UpdateExpense(expense);
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Éxito,
                        ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                        ObjectSubType = expense.DocSubType,
                        ObjectID = expense.Id,
                        ActivityCode = "0",
                        ActivityMessage = "Se ha realizado la cancelación del gasto en SAP exitosamente.",
                        IsHidden = true,
                    };
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);

                    Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);

                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Gasto,
                        ObjectSubType = expense.DocSubType,
                        ObjectID = expense.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = ex.Message
                    };
                }
                finally
                {
                    if (activity != null) ActivityDAO.CreateActivity(activity);
                }
            }
        }

        private void CancelarPagoEfectuado(ServiceLayerConnection cnn, int docEntry)
        {
            IRestResponse iResponse;
            int times = 2;
            while (times != 0)
            {
                try
                {
                    iResponse = new VendorPaymentDAO(cnn).CancelVendorPayment(docEntry);
                    if (iResponse.StatusCode != HttpStatusCode.NoContent)
                    {
                        var message = new ExceptionHandler(iResponse.Content).ErrorMessage;
                        if (!string.IsNullOrEmpty(message))
                        {
                            throw new Exception("[ServiceLayer.Exception] (CancelVendorPayment) Message: " + message);
                        }
                        else
                        {
                            times--;
                            continue;
                        }
                    }
                    break;
                }
                catch (System.Exception)
                {
                    throw;
                }
            }
        }

        private void CancelarPagoRecibido(ServiceLayerConnection cnn, int docEntry)
        {
            IRestResponse iResponse;
            int times = 2;
            while (times != 0)
            {
                try
                {
                    iResponse = new IncomingPaymentDAO(cnn).CancelIncomingPayment(docEntry);
                    if (iResponse.StatusCode != HttpStatusCode.NoContent)
                    {
                        var message = new ExceptionHandler(iResponse.Content).ErrorMessage;
                        if (!string.IsNullOrEmpty(message))
                        {
                            throw new Exception("[ServiceLayer.Exception] (CancelIncomingPayment) Message: " + message);
                        }
                        else
                        {
                            times--;
                            continue;
                        }
                    }
                    break;
                }
                catch (System.Exception)
                {
                    throw;
                }
            }
        }

        private void CancelarFacturaDeProveedor(ServiceLayerConnection cnn, int docEntry)
        {
            IRestResponse iResponse;
            int times = 2;
            while (times != 0)
            {
                try
                {
                    iResponse = new PurchaseInvoiceDAO(cnn).CancelPurchaseInvoice(docEntry);
                    if (iResponse.StatusCode != HttpStatusCode.NoContent)
                    {
                        var message = new ExceptionHandler(iResponse.Content).ErrorMessage;
                        if (!string.IsNullOrEmpty(message))
                        {
                            throw new Exception("[ServiceLayer.Exception] (CancelPurchaseInvoice) Message: " + message);
                        }
                        else
                        {
                            times--;
                            continue;
                        }
                    }
                    break;
                }
                catch (System.Exception)
                {
                    throw;
                }
            }
        }

        private void CancelarNotaDeCreditoClientes(ServiceLayerConnection cnn, int docEntry)
        {
            IRestResponse iResponse;
            int times = 2;
            while (times != 0)
            {
                try
                {
                    iResponse = new CreditNoteDAO(cnn).CancelCreditNote(docEntry);
                    if (iResponse.StatusCode != HttpStatusCode.NoContent)
                    {
                        var message = new ExceptionHandler(iResponse.Content).ErrorMessage;
                        if (!string.IsNullOrEmpty(message))
                        {
                            throw new Exception("[ServiceLayer.Exception] (CancelCreditNote) Message: " + message);
                        }
                        else
                        {
                            times--;
                            continue;
                        }
                    }
                    break;
                }
                catch (System.Exception)
                {
                    throw;
                }
            }
        }

        private void CancelarAsiento(ServiceLayerConnection cnn, int transId)
        {
            IRestResponse iResponse;
            int times = 2;
            while (times != 0)
            {
                try
                {
                    iResponse = new JournalEntryDAO(cnn).CancelJournalEntry(transId);
                    if (iResponse.StatusCode != HttpStatusCode.NoContent)
                    {
                        var message = new ExceptionHandler(iResponse.Content).ErrorMessage;
                        if (!string.IsNullOrEmpty(message))
                        {
                            throw new Exception("[ServiceLayer.Exception] (CancelJournalEntry) Message: " + message);
                        }
                        else
                        {
                            times--;
                            continue;
                        }
                    }
                    break;
                }
                catch (System.Exception)
                {
                    throw;
                }
            }
        }
    }
}
