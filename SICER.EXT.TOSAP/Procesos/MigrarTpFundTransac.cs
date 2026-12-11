using log4net;
using SICER.COMMON.Dao;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.Domains;
using SICER.COMMON.Enums.Others;
using SICER.COMMON.Models;
using SICER.COMMON.SAP.DIAPI;
using SICER.EXT.TOSAP.Herramientas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SICER.EXT.TOSAP.Procesos
{
    class MigrarTpFundTransac : Comunes
    {
        private string msg;
        static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public MigrarTpFundTransac()
        {
            Currency mainCurr;
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    mainCurr = CurrencyDAO.GetMainCurrency(company.Id);
                    if (mainCurr == null)
                    {
                        msg = "[MigrarTpFundTransac] No se ha especificado la moneda principal de la compañía '"
                            + company.CompanyName + "'. Operación cancelada.";
                        Console.WriteLine(msg);
                        log.Info(msg);
                        continue;
                    }

                    using (var cnn = new DIAPIConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw,
                        Environment.GetEnvironmentVariable("SICER_B1_USER"),
                        Environment.GetEnvironmentVariable("SICER_B1_PASSWORD"), 9,
                        Environment.GetEnvironmentVariable("SICER_B1_DBSERVER"),
                        Environment.GetEnvironmentVariable("SICER_B1_LICENSESERVER")))
                    {
                        ProcessTpFundTransacInSAP(cnn, company, mainCurr);
                    }
                }
            }
            catch (System.Exception ex)
            {
                msg = "[MigrarTpFundTransac][System.Exception] Message: " + ex.Message;
                Console.WriteLine(msg);
                log.Info(msg);
            }
        }

        private void ProcessTpFundTransacInSAP(DIAPIConnection cnn, Company company, Currency mainCurr)
        {
            List<TpFundTransac> tpFundTransacs;
            TpFundTransac tpFundTransac;

            tpFundTransacs = TpFundTransacDAO.GetPendentsTpFundTransactions(company.Id);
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
                            break;
                        case TpFundTransSubTypeEnum.Transferencia_de_fondo:
                            break;
                        case TpFundTransSubTypeEnum.Transferencia_entre_fondos:
                            break;
                        case TpFundTransSubTypeEnum.Devolución:
                            break;
                        case TpFundTransSubTypeEnum.Compensación:
                            break;
                        case TpFundTransSubTypeEnum.Gastos_de_clientes:
                            CrearSubTransaccionRendicionEnSAP(cnn, company, ref tpFundTransac, mainCurr);
                            break;
                        case TpFundTransSubTypeEnum.Clausura:
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    msg = ("[MigrarTpFundTransac] Transacción N° " + tpFundTransac.Id + " no procesada. Mensaje: " + ex.Message);
                    Console.WriteLine(msg);
                    log.Info(msg);
                }
                finally
                {

                }
            }
        }

        private void CrearSubTransaccionRendicionEnSAP(DIAPIConnection cnn, Company company, ref TpFundTransac tpFundTransac, Currency mainCurr)
        {
            SAPbobsCOM.JournalEntries oJournalEntry;
            string sCardCode = string.Empty;
            //Policy policy = expense.Policy ?? PolicyDAO.GetPolicyById(expense.IdPolicy);
            TpFund tpFund = TpFundDAO.GetTpFundById(tpFundTransac.IdTpFund);
            BPartner bPartner = tpFund.BPartner ?? BPartnerDAO.GetBPartnerById(tpFund.IdBPartner);

            oJournalEntry = (SAPbobsCOM.JournalEntries)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);

            oJournalEntry.ReferenceDate = tpFundTransac.TransDate;
            oJournalEntry.DueDate = tpFundTransac.TransDate;
            oJournalEntry.TaxDate = tpFundTransac.TransDate;

            oJournalEntry.Lines.AccountCode = tpFundTransac.AccountCode;
            oJournalEntry.Lines.ShortName = tpFundTransac.AccountCode;
            oJournalEntry.Lines.Reference1 = tpFundTransac.OperationCode;
            oJournalEntry.Lines.TaxDate = tpFundTransac.TransDate;
            oJournalEntry.Lines.DueDate = tpFundTransac.TransDate;
            oJournalEntry.Lines.VatDate = tpFundTransac.TransDate;
            oJournalEntry.Lines.FCCurrency = mainCurr.CurrCode == tpFundTransac.TransCurr ? null : tpFundTransac.TransCurr;
            oJournalEntry.Lines.Debit = 0;
            oJournalEntry.Lines.FCDebit = 0;
            oJournalEntry.Lines.Credit = Convert.ToDouble(tpFundTransac.Credit == 0 && tpFundTransac.FCCredit != 0 ? ConvertToLocalCurr(tpFundTransac.FCCredit, tpFundTransac.TransRate) : tpFundTransac.Credit);
            oJournalEntry.Lines.FCCredit = Convert.ToDouble(tpFundTransac.FCCredit);

            oJournalEntry.Lines.Add();

            oJournalEntry.Lines.AccountCode = tpFund.AccountCode;
            oJournalEntry.Lines.ShortName = bPartner.CardCode;
            oJournalEntry.Lines.Reference1 = tpFund.TpFundCode;
            oJournalEntry.Lines.TaxDate = tpFundTransac.TransDate;
            oJournalEntry.Lines.DueDate = tpFundTransac.TransDate;
            oJournalEntry.Lines.VatDate = tpFundTransac.TransDate;
            oJournalEntry.Lines.FCCurrency = mainCurr.CurrCode == tpFundTransac.TransCurr ? null : tpFundTransac.TransCurr;
            oJournalEntry.Lines.Debit = Convert.ToDouble(tpFundTransac.Credit == 0 && tpFundTransac.FCCredit != 0 ? ConvertToLocalCurr(tpFundTransac.FCCredit, tpFundTransac.TransRate) : tpFundTransac.Credit);
            oJournalEntry.Lines.FCDebit = Convert.ToDouble(tpFundTransac.FCCredit);
            oJournalEntry.Lines.Credit = 0;
            oJournalEntry.Lines.FCCredit = 0;

            oJournalEntry.Lines.Add();

            if (oJournalEntry.Add() != 0)
            {
                cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);

                throw new System.Exception("DI API ERROR (oPayments): [" + errorCode + "] " + errorMessage);
            }
            else
            {
                oJournalEntry.GetByKey(int.Parse(cnn.oCompany.GetNewObjectKey()));

                tpFundTransac.IsIntegrated = true;
                tpFundTransac.IntegrationDate = DateTime.Today;
                tpFundTransac.IntegrationCode = oJournalEntry.JdtNum.ToString();
            }
        }
    }
}
