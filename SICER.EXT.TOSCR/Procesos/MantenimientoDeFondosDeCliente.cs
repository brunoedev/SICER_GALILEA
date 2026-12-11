using log4net;
using SICER.EXT.TOSCR.Libreria.Dao;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.Others;
using SICER.EXT.TOSCR.Libreria.Extensions;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods;
using SICER.EXT.TOSCR.Libreria.Exception.SicerException;

using SICER.EXT.TOSCR.Herramientas;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Web.Script.Serialization;
using SICER.EXT.TOSCR.Libreria.DTOs;

namespace SICER.EXT.TOSCR.Procesos
{
    class MantenimientoDeFondosDeTerceros : Useful
    {
        public MantenimientoDeFondosDeTerceros()
        {
            string methodName = "MantenimientoDeFondosDeTerceros/MantenimientoDeFondosDeTerceros";
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();
                foreach (var company in companies)
                {
                    if (!company.ActTpFundMaint) continue;

                    if (company.DBType == (int)SAPbobsCOM.BoDataServerTypes.dst_HANADB)
                    {
                        using (var slc = new ServiceLayerConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw))
                        {
                            MantenimientoDeNuevosFondos(slc, company, company.MainCurrency);

                            MantenimientoDeFondosCancelados(slc, company, company.MainCurrency);
                        }
                    }
                    else
                    {
                        // TODO: MantenimientoDeFondosDeTerceros DI API
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }

        private void MantenimientoDeNuevosFondos(ServiceLayerConnection slc, Company company, string mainCurrency)
        {
            string queryFilter;
            string errorMessage = string.Empty;
            List<IncomingPayments> incomingPayments;
            BusinessPartners employ;
            BPartner bPartner;
            TpFund tpFund = null;
            bool bIsFC = false;
            TpFundTransac tpFundTransac;
            bool bSuccess = true;
            ServiceActivity activity = null;
            decimal amountPaid, amountPaidFC, total, totalFC, tpFundAmnt, tpFundAmntFC;
            string methodName = "MantenimientoDeFondosDeCliente/MantenimientoDeNuevosFondos";
            try
            {
                queryFilter = "?$filter=U_MSS_SERIE ne '--' and U_SCR_MGD eq 'N' and Cancelled eq 'N' and DocType eq 'C' ";

                var serviceActivities = ActivityDAO.GetServiceActivities(idCompany: company.Id
                    , activityType: (int)ActivityTypeEnum.Error
                    , objectType: (int)ActivityObjectTypeEnum.Fondo_de_cliente
                    , isHidden: false);

                foreach (var item in serviceActivities)
                {
                    queryFilter += $" and DocEntry ne {item.ObjectID}";
                }

                //if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                //{
                //    queryFilter += " and U_MSS_WRE_Migrado  eq 'N'";
                //}

                incomingPayments = IncomingPaymentDAO.Search(slc, queryFilter, out errorMessage);
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    throw new Exception(errorMessage);
                }

                foreach (var incomingPayment in incomingPayments)
                {
                    try
                    {
                        //Actualizamos el documento para asegurarnos que no tiene errores. P. ej. "Asignación de flujo de caja desequilibrado" (Del 13/08/2020 en REM)
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "N", message: "Se ha identificado este documento como pendiente [MantenimientoDeNuevosFondos].");
                        if (bSuccess == false) continue;

                        bIsFC = !(incomingPayment.DocCurrency == company.MainCurrency);
                        //Armamos el filtro para obtener el empleado por cada pago recibido
                        var bpFilter = "?$filter=CardType eq 'S' and contains(AliasName, '" + incomingPayment.U_MSS_ABOR + "')";
                        //Obtenemos al abogado (Socio de negocio)
                        employ = BusinessPartnerDAO.Search(slc, bpFilter, out errorMessage).FirstOrDefault();
                        if (employ == null || !string.IsNullOrEmpty(errorMessage))
                        {
                            if (string.IsNullOrEmpty(errorMessage))
                            {
                                errorMessage = "El pago recibido no tiene un código de abogado válido. Esto puede ser causado porque el abogado no es un SN de tipo proveedor o no se ha identificado un único SN con este alias.";
                            }

                            throw new SicerException(errorMessage);
                        }

                        // Obtenemos la política de fondo según la cuenta contable en el pago
                        var policies = PolicyDAO.GetPolicies(idCompany: company.Id.ToString(), type: "F",
                                   account: incomingPayment.ControlAccount, currency: incomingPayment.DocCurrency);

                        var policy = policies != null ? policies.FirstOrDefault() : null;
                        if (policy == null)
                        {
                            throw new SicerException("No se ha identificado una política de fondo que coincida con la cuenta asociada en el pago recibido.");
                        }

                        // Obtenemos el SN (cliente) desde la base de datos SICER. En caso no exista en esta última ubicación, lo creamos.
                        bPartner = BPartnerDAO.Search(idCompany: company.Id, cardCode: incomingPayment.CardCode, cardType: "C").FirstOrDefault();
                        if (bPartner == null)
                        {
                            // Obtenemos el SN desde SAP con todas sus propiedades.
                            if (BusinessPartnerDAO.GetById(slc, incomingPayment.CardCode, out BusinessPartners businessPartner, out errorMessage))
                            {
                                bPartner = new BPartner();
                                bPartner.IdCompany = company.Id;
                                bPartner.CardCode = businessPartner.CardCode;
                                bPartner.CardName = businessPartner.CardName;
                                bPartner.CardType = businessPartner.CardType == "cSupplier" ? "S" : "C";
                                bPartner.LicTradNum = businessPartner.FederalTaxID;
                                switch (businessPartner.CompanyPrivate)
                                {
                                    case "cCompany":
                                        bPartner.CmpPrivate = "C";
                                        break;
                                    default:
                                        // Todo: Averiguar todas las cadenas posibles para esta propiedad en SL, mientras tanto...
                                        bPartner.CmpPrivate = "C";
                                        break;
                                }
                                bPartner.U_MSSL_BEC = (businessPartner.U_MSSL_BEC ?? "2") == "2" ? false : true;
                                bPartner.U_MSSL_BCC = (businessPartner.U_MSSL_BCC ?? "2") == "2" ? false : true;
                                bPartner.U_MSSL_BCD = (businessPartner.U_MSSL_BCD ?? "2") == "2" ? false : true;
                                bPartner.U_MSSL_BAR = (businessPartner.U_MSSL_BAR ?? "N") == "N" ? false : true;
                                bPartner.IdCreaUser = 0;
                                bPartner.IsIntegrated = true;
                                bPartner.IntegrationDate = DateTime.Today;
                                bPartner.IsDeleted = false;

                                //bPartner = BPartnerDAO.CreateBPartner(bPartner);
                                ResponseModel<ResponseDTO> IdBPartner = BPartnerDAO.CreateBPartner(bPartner);
                                bPartner.Id = IdBPartner.Entity.Id;

                            }
                            else
                            {
                                throw new SicerException(errorMessage);
                            }
                        }

                        // Construimos el objeto TpFund (Fondo de tercero/cliente)

                        tpFund = new TpFund();
                        tpFund.IdCompany = company.Id;
                        tpFund.IdPolicy = policy.Id;
                        tpFund.IdBPartner = bPartner.Id;
                        tpFund.IdCreaUser = 0;
                        tpFund.IsDeleted = false;
                        tpFund.AccountCode = incomingPayment.ControlAccount;
                        tpFund.OpeningDate = DateTime.Today;
                        tpFund.CreatedAt = DateTime.Today;
                        tpFund.TpFundName = string.Join("-"
                            , bPartner.CardName
                            , (incomingPayment.U_MSS_CDOS ?? "").Contains("-") ? incomingPayment.U_MSS_CDOS.Substring(0, incomingPayment.U_MSS_CDOS.IndexOf('-')) : (incomingPayment.U_MSS_CDOS ?? "") // <= OrderCode
                            , employ.AliasName);

                        tpFund.Comments = incomingPayment.JournalRemarks.GetStringBySize(255);

                        tpFund.OrderCode = (incomingPayment.U_MSS_CDOS ?? "").Contains("-") ? incomingPayment.U_MSS_CDOS.Substring(0, incomingPayment.U_MSS_CDOS.IndexOf('-')) : (incomingPayment.U_MSS_CDOS ?? "");
                        tpFund.OrderName = (incomingPayment.U_MSS_CDOS ?? "").Contains("-") ? incomingPayment.U_MSS_CDOS.Substring((incomingPayment.U_MSS_CDOS.IndexOf('-') + 1), (incomingPayment.U_MSS_CDOS.Length - incomingPayment.U_MSS_CDOS.IndexOf('-') - 1)) : (incomingPayment.U_MSS_CDOS ?? "");

                        tpFund.EmployName = employ.CardName;
                        tpFund.EmployEmail = employ.EmailAddress;

                        tpFund.FundCurr = incomingPayment.DocCurrency;

                        tpFund.TpFundType = incomingPayment.U_MSS_SERIE == "PFON" ? (int)TpFundTypeEnums.Caja_chica : incomingPayment.U_MSS_SERIE == "ABEX" ? (int)TpFundTypeEnums.Abono_en_exceso : (int)TpFundTypeEnums.Caja_trámite;
                        tpFund.Status = (int)TpFundStatusEnums.Aperturado;
                        tpFund.StrUsFldVls_1 = (incomingPayment.U_MSS_CDPL ?? "").ToString(); // planilla_ingreso
                        tpFund.StrUsFldVls_2 = (incomingPayment.U_MSS_FCPL ?? "").ToString(); // planilla_fecha

                        //decimal amountPaid = (incomingPayment.TransferSum ?? 0) + (incomingPayment.CashSum ?? 0) + (incomingPayment.BankChargeAmount ?? 0);
                        //decimal amountPaidFC = bIsFC ? Math.Round((incomingPayment.TransferSum ?? 0) / (incomingPayment.DocRate ?? 1), company.NumberDecimal) + (incomingPayment.CashSumFC ?? 0) + (incomingPayment.BankChargeAmountInFC ?? 0) : 0;

                        //decimal total = incomingPayment.PaymentInvoices.Sum(i => (i.SumApplied ?? 0));
                        //decimal totalFC = bIsFC ? incomingPayment.PaymentInvoices.Sum(i => (i.AppliedFC ?? 0)) : 0;

                        //decimal tpFundAmnt = amountPaid - total;
                        //decimal tpFundAmntFC = amountPaidFC - totalFC;

                        //if (tpFundAmnt < 0 || tpFundAmntFC < 0) // Significa que el pago fue por menos del total, lo que significa que no hay fondo disponible
                        //{
                        //    throw new SicerException("No se ha identificado que el pago recibido tenga un pago a cuenta necesario para la creación de un fondo de cliente.");
                        //}

                        // Los campos que se consultan en este XSJS, no con accesibles desde el objeto Service Layer para incomingPayments, es por ello que se elaboró este servicio:
                        var iPaymentInfo = new IncomingPaymentXS().GetIncomingPaymentByIdXS(company.SAPdbName, incomingPayment.DocEntry.Value);
                        iPaymentInfo.NoDocSumFC = string.IsNullOrEmpty(iPaymentInfo.NoDocSumFC) ? "0" : iPaymentInfo.NoDocSumFC;
                        iPaymentInfo.NoDocSum = string.IsNullOrEmpty(iPaymentInfo.NoDocSum) ? "0" : iPaymentInfo.NoDocSum;
                        if (iPaymentInfo.PayNoDoc == "Y" && decimal.TryParse(iPaymentInfo.NoDocSum, out tpFundAmnt) && decimal.TryParse(iPaymentInfo.NoDocSumFC, out tpFundAmntFC))
                        {
                            if (tpFundAmnt < 0 || tpFundAmntFC < 0) // Significa que el pago fue por menos del total, lo que significa que no hay fondo disponible
                            {
                                throw new SicerException("(1) No se ha identificado que el pago recibido tenga un pago a cuenta necesario para la creación de un fondo de cliente.");
                            }
                        }
                        else // Simplemente otra forma de calcular en caso la anterior no recupere datos válidos. (Forma original, Service Layer puro)
                        {
                            amountPaid = (incomingPayment.TransferSum ?? 0) + (incomingPayment.CashSum ?? 0) + (incomingPayment.BankChargeAmount ?? 0);
                            amountPaidFC = bIsFC ? Math.Round((incomingPayment.TransferSum ?? 0) / (incomingPayment.DocRate ?? 1), company.NumberDecimal) + (incomingPayment.CashSumFC ?? 0) + (incomingPayment.BankChargeAmountInFC ?? 0) : 0;

                            total = incomingPayment.PaymentInvoices.Sum(i => (i.SumApplied ?? 0));
                            totalFC = bIsFC ? incomingPayment.PaymentInvoices.Sum(i => (i.AppliedFC ?? 0)) : 0;

                            tpFundAmnt = amountPaid - total;
                            tpFundAmntFC = amountPaidFC - totalFC;

                            if (tpFundAmnt < 0 || tpFundAmntFC < 0) // Significa que el pago fue por menos del total, lo que significa que no hay fondo disponible
                            {
                                throw new SicerException("(2) No se ha identificado que el pago recibido tenga un pago a cuenta necesario para la creación de un fondo de cliente.");
                            }
                        }

                        if (bIsFC)
                        {
                            tpFund.TpFundAmnt = 0;
                            tpFund.TpFundAmntFC = tpFundAmntFC;
                        }
                        else
                        {
                            tpFund.TpFundAmnt = tpFundAmnt;
                            tpFund.TpFundAmntFC = 0;
                        }

                        //Construimos el tpFundTransac
                        tpFundTransac = new TpFundTransac();
                        tpFundTransac.IdCompany = company.Id;
                        tpFundTransac.AccountCode = incomingPayment.TransferAccount ?? incomingPayment.CashAccount ?? incomingPayment.CheckAccount;
                        tpFundTransac.TransDate = incomingPayment.TaxDate.Value;
                        tpFundTransac.TransType = (int)TpFundTransTypeEnum.Abono;
                        tpFundTransac.TransSubType = (int)TpFundTransSubTypeEnum.Apertura;
                        //if ((incomingPayment.CheckAccount ?? "") != "")
                        //{
                        //    tpFundTransac.PaymentMethod = (int)TpFundTransPaymentMethodEnum.Cheque;
                        //}
                        if ((incomingPayment.CashAccount ?? "") != "")
                        {
                            tpFundTransac.PaymentMethod = (int)TpFundTransPaymentMethodEnum.Efectivo;
                        }
                        if ((incomingPayment.TransferAccount ?? "") != "")
                        {
                            tpFundTransac.PaymentMethod = (int)TpFundTransPaymentMethodEnum.Transferencia;
                        }
                        tpFundTransac.OperationCode = incomingPayment.TransferReference ?? "";
                        tpFundTransac.TransCurr = incomingPayment.DocCurrency;
                        tpFundTransac.TransRate = bIsFC ? incomingPayment.DocRate : null;
                        tpFundTransac.Debit = tpFundAmnt;
                        tpFundTransac.FCDebit = tpFundAmntFC;
                        tpFundTransac.TransAmnt = tpFundAmnt;
                        tpFundTransac.FCTransAmnt = tpFundAmntFC;
                        tpFundTransac.Comment = incomingPayment.JournalRemarks.GetStringBySize(250);
                        tpFundTransac.IdCreaUser = 0;
                        tpFundTransac.CreatedAt = DateTime.Today;
                        tpFundTransac.IsDeleted = false;
                        tpFundTransac.IsIntegrated = true;
                        tpFundTransac.IntegrationDate = DateTime.Today;
                        tpFundTransac.IntegrationCode = incomingPayment.DocEntry.Value.ToString();
                        tpFundTransac.IntegrationType = (int)TpFundTransIntegrationTypeEnum.Pago_recibido;
                        tpFundTransac.PaymentDocEntry = incomingPayment.DocEntry.Value.ToString();

                        tpFund.TpFundTransac = new List<TpFundTransac>() { tpFundTransac };

                        tpFund = TpFundDAO.CreateTpFund(tpFund);


                        //Obtenemos nuevamente el fondo, debido a que el trigger contruye el código de fondo luego de que el fondo se ha creado en la base de datos. Comprobamos primero: 
                        if ((tpFund.TpFundCode ?? "") == "")
                        {
                            tpFund = TpFundDAO.GetTpFundById(tpFund.Id);
                        }

                        // Actualizamos el pago recibido
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "Y", tpFundCode: tpFund.TpFundCode);
                        if (bSuccess == false)
                        {
                            tpFund.IdUpdUser = 0; // SYSTEM
                            TpFundDAO.DeleteTpFund(tpFund);
                        }
                    }
                    catch (WebException we)
                    {
                        Logger.LoggerInstance().LogError(we, methodName, string.Empty, Environment.MachineName, string.Empty);
                        if (we.Response == null)
                        {
                            errorMessage = we.Message;
                        }
                        else
                        {
                            HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                            StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                            var js = new JavaScriptSerializer();
                            SrvException error = js.Deserialize<SrvException>(reader.ReadToEnd());

                            if (error != null)
                            {
                                errorMessage = ("[" + error.Capa + ".Exception] " + error.Descripcion);
                            }
                            else
                            {
                                errorMessage = "Error desconocido de tipo WebException";
                            }
                        }

                        // Actualizamos el pago recibido
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "Y", message: errorMessage);
                        if (bSuccess == false && tpFund != null)
                        {
                            tpFund.IdUpdUser = 0; // SYSTEM
                            TpFundDAO.DeleteTpFund(tpFund);
                        }

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Fondo_de_cliente,
                            ObjectSubType = -1,
                            ObjectID = incomingPayment.DocEntry,
                            ActivityCode = "-9997",
                            ActivityMessage = errorMessage
                        };

                        continue;
                    }
                    catch (SicerException sx)
                    {
                        Logger.LoggerInstance().LogError(sx, methodName, string.Empty, Environment.MachineName, string.Empty);
                        // Actualizamos el pago recibido
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "Y", message: sx.Message);
                        if (bSuccess == false && tpFund != null)
                        {
                            tpFund.IdUpdUser = 0; // SYSTEM
                            TpFundDAO.DeleteTpFund(tpFund);
                        }

                        errorMessage = ("[SicerException] [DocEntry: " + incomingPayment.DocEntry.Value + "] " + sx.Message);

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Fondo_de_cliente,
                            ObjectSubType = -1,
                            ObjectID = incomingPayment.DocEntry,
                            ActivityCode = "-9998",
                            ActivityMessage = errorMessage
                        };

                        
                        continue;
                    }
                    catch (Exception ex)
                    {
                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                        // Actualizamos el pago recibido
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "Y", message: ex.Message);
                        if (bSuccess == false && tpFund != null)
                        {
                            tpFund.IdUpdUser = 0; // SYSTEM
                            TpFundDAO.DeleteTpFund(tpFund);
                        }

                        errorMessage = "(MantenimientoDeNuevosFondos) [" + ex.GetType().ToString() + "] DocEntry: " + incomingPayment.DocEntry.Value + " Message: " + ex.Message;

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Fondo_de_cliente,
                            ObjectSubType = -1,
                            ObjectID = incomingPayment.DocEntry,
                            ActivityCode = "-9999",
                            ActivityMessage = errorMessage
                        };

                        continue;
                    }
                    finally
                    {
                        if (activity != null)
                        {
                            ActivityDAO.CreateActivity(activity);
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }

        private void MantenimientoDeFondosCancelados(ServiceLayerConnection slc, Company company, string mainCurrency)
        {
            string query;
            string filter;
            string errorMessage = string.Empty;
            string tpFundCode = string.Empty;
            List<IncomingPayments> incomingPayments;
            TpFund tpFund;
            bool bSuccess = true;
            ServiceActivity activity = null;
            string methodName = "MantenimientoDeFondosDeCliente/MantenimientoDeFondosCancelados";
            try
            {
                query = "?$select=DocEntry,U_SCR_COS ";
                filter = "&$filter=U_MSS_SERIE ne '--' and U_SCR_MGD eq 'Y' and Cancelled eq 'Y' and DocType eq 'C' ";
                if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                {
                    query += ",U_MSS_NROPF ";
                    //filter += " and U_MSS_WRE_Migrado  eq 'Y'";
                }

                var serviceActivities = ActivityDAO.GetServiceActivities(idCompany: company.Id
                   , activityType: (int)ActivityTypeEnum.Error
                   , objectType: (int)ActivityObjectTypeEnum.Fondo_de_cliente
                   , isHidden: false);

                foreach (var item in serviceActivities)
                {
                    filter += $" and DocEntry ne {item.ObjectID}";
                }

                incomingPayments = IncomingPaymentDAO.Search(slc, query + filter, out errorMessage);
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    throw new Exception(errorMessage);
                }

                foreach (var incomingPayment in incomingPayments)
                {
                    try
                    {
                        //Actualizamos el documento para asegurarnos que no tiene errores. P. ej. "Asignación de flujo de caja desequilibrado" (Del 13/08/2020 en REM)
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "N", message: "Se ha identificado este documento como pendiente [MantenimientoDeFondosCancelados].");
                        if (bSuccess == false) continue;

                        if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                        {
                            tpFundCode = incomingPayment.U_MSS_NROPF;
                        }
                        else
                        {
                            tpFundCode = incomingPayment.U_SCR_COS;
                        }

                        tpFund = TpFundDAO.GetTpFunds(tpFundCode: tpFundCode).FirstOrDefault();

                        if (tpFund == null)
                        {
                            UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "N", tpFundCode: tpFundCode, message: "No se ha podido identificar en SICER el fondo de cliente con código '" + tpFundCode + "'");
                        }
                        else
                        {
                            tpFund.IdUpdUser = 0;
                            TpFundDAO.DeleteTpFund(tpFund);

                            UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "N", tpFundCode: tpFundCode);
                        }
                    }
                    catch (WebException we)
                    {
                        Logger.LoggerInstance().LogError(we, methodName, string.Empty, Environment.MachineName, string.Empty);
                        if (we.Response == null)
                        {
                            errorMessage = we.Message;
                        }
                        else
                        {
                            HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                            StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                            var js = new JavaScriptSerializer();
                            SrvException error = js.Deserialize<SrvException>(reader.ReadToEnd());

                            if (error != null)
                            {
                                errorMessage = ("[" + error.Capa + ".Exception] " + error.Descripcion);
                            }
                            else
                            {
                                errorMessage = "Error desconocido de tipo WebException";
                            }
                        }

                        // Actualizamos el pago recibido
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "N", tpFundCode: tpFundCode, message: errorMessage);

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Fondo_de_cliente,
                            ObjectSubType = -1,
                            ObjectID = incomingPayment.DocEntry,
                            ActivityCode = "-9997",
                            ActivityMessage = errorMessage
                        };

                        continue;
                    }
                    catch (SicerException sx)
                    {
                        Logger.LoggerInstance().LogError(sx, methodName, string.Empty, Environment.MachineName, string.Empty);
                        // Actualizamos el pago recibido
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "N", tpFundCode: tpFundCode, message: sx.Message);

                        errorMessage = ("[SicerException] [DocEntry: " + incomingPayment.DocEntry.Value + "] " + sx.Message);

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Fondo_de_cliente,
                            ObjectSubType = -1,
                            ObjectID = incomingPayment.DocEntry,
                            ActivityCode = "-9998",
                            ActivityMessage = errorMessage
                        };

                        continue;
                    }
                    catch (Exception ex)
                    {
                        Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
                        // Actualizamos el pago recibido
                        UpdateIncomingPayment(out bSuccess, slc, company, incomingPayment.DocEntry.Value, "N", tpFundCode: tpFundCode, message: ex.Message);

                        errorMessage = "(MantenimientoDeFondosCancelados) [" + ex.GetType().ToString() + "] DocEntry: " + incomingPayment.DocEntry.Value + " Message: " + ex.Message;

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Fondo_de_cliente,
                            ObjectSubType = -1,
                            ObjectID = incomingPayment.DocEntry,
                            ActivityCode = "-9998",
                            ActivityMessage = errorMessage
                        };

                        continue;
                    }
                    finally
                    {
                        if (activity != null)
                        {
                            ActivityDAO.CreateActivity(activity);
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }

        private void UpdateIncomingPayment(out bool bSuccess, ServiceLayerConnection slc, Company company, int docEntry, string migrado, string tpFundCode = "", string message = "")
        {
            bSuccess = true;
            ServiceActivity activity;
            // Obtenemos y actualizamos el pago recibido
            //var iResponse = new IncomingPaymentDAO(slc).GetIncomingPayment(docEntry);
            //if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            //{
            //    throw new SicerException("[ServiceLayer.Exception] (GetIncomingPayment) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);
            //}
            //var incomingPayment = new JavaScriptSerializer().Deserialize<IncomingPayments>(iResponse.Content);

            // No inicializamos el objeto IncomingPayments para poder hacer el PATCH solo con los parámetros que queremos actualizar:
            var incomingPayment = new IncomingPayments(false);

            incomingPayment.DocEntry = docEntry;
            incomingPayment.U_SCR_MGD = migrado;
            incomingPayment.U_SCR_COS = tpFundCode;
            incomingPayment.U_SCR_MMI = message;

            if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
            {
                incomingPayment.U_MSS_WRE_Migrado = migrado;
                incomingPayment.U_MSS_NROPF = tpFundCode;
            }

            var iResponse = new IncomingPaymentDAO(slc).UpdateIncomingPayment(incomingPayment);
            if (iResponse.StatusCode != HttpStatusCode.NoContent)
            {
                //throw new SicerException("[ServiceLayer.Exception] (UpdateIncomingPayment) " +
                //    "Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);

                bSuccess = false;
                activity = new ServiceActivity()
                {
                    IdCompany = company.Id,
                    ActivityType = (int)ActivityTypeEnum.Error,
                    ObjectType = (int)ActivityObjectTypeEnum.Fondo_de_cliente,
                    ObjectSubType = -1,
                    ObjectID = docEntry,
                    ActivityCode = "-9999",
                    ActivityMessage = $"[MantenimientoDeFondosDeCliente.UpdateIncomingPayment] { new ExceptionHandler(iResponse.Content).ErrorMessage } "
                };

                ActivityDAO.CreateActivity(activity);
            }
        }
    }
}
