using RestSharp;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.Domains;
using SICER.COMMON.UriColl.BSL;
using SICER.EXT.TOSCR.Modelo;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Script.Serialization;
using SICER.COMMON.Tools;
using SICER.COMMON.Models;

namespace SICER.EXT.TOSCR.Dao
{
    public class tpfund
    {
        public static TpFund castTPFundVMToTpFund(Resultado model, Company company, string funcurr)
        {
            var tpFund = new TpFund();
            decimal monedalocal, monedaextranjero;
                                 
            tpFund.TpFundName = model.NombreCliente + "-" + model.Codigoencargo + "-" + model.Alias;

            tpFund.Comments = model.Glosa_Operacion;
            tpFund.TpFundAmntFC = 0; // model.FCTransAmnt;
            tpFund.TpFundAmnt = 0; // model.TransAmnt;
            //tpFund.IdBPartner = model.IdBPartner;
            tpFund.OrderCode = model.Codigoencargo;
            tpFund.OrderName = model.Encargo;
            
            string employName = model.Alias;
            if (!string.IsNullOrEmpty(model.CardNameAbogado))
                employName = string.Join("-", new string[] { employName, model.CardNameAbogado });
            tpFund.EmployName = employName;

            tpFund.EmployEmail = model.E_Mail;

            tpFund.Balance = 0; // model.TransAmnt;
            tpFund.FundCurr = model.Moneda;

            tpFund.TpFundType = (int)TpFundTypeEnums.Caja_chica;
            tpFund.Status = (int)TpFundStatusEnums.Aperturado;
            tpFund.StrUsFldVls_1 = model.planilla_ingreso;
            tpFund.StrUsFldVls_2 = model.planilla_fecha;

            if (funcurr == model.Moneda)
            {
                monedalocal = model.Total - model.MontoPagado;
                monedaextranjero = 0;
            }
            else
            {
                monedalocal = 0;
                monedaextranjero = Math.Round((model.Total / model.DocRate) - model.MontoPagadoFC, company.NumberDecimal);

            }

            var mList = new List<TpFundTransac>();
            mList.Add(new TpFundTransac()
            {
                IdCompany = company.Id,
                AccountCode = model.TransferAccount,
                TransDate = model.Fecha_Operacion,
                TransType = (int)TpFundTransTypeEnum.Abono,
                TransSubType = (int)TpFundTransSubTypeEnum.Apertura,
                PaymentMethod = (int)TpFundTransPaymentMethodEnum.Transferencia,
                OperationCode = model.TransferReference,
                TransCurr = model.Moneda,
                TransRate = model.DocRate,
                //moneda local
                Debit = model.Total - model.MontoPagado,
                Credit = 0,
                FCDebit = Math.Round(((model.Total) * (model.DocRate)) - model.MontoPagadoFC, company.NumberDecimal),
                FCCredit = 0,
                TransAmnt = monedalocal,
                FCTransAmnt = monedaextranjero,
                Comment = model.Glosa_Operacion,
                CreatedAt = DateTime.Today,
                IdCreaUser = 0,
                IsDeleted = false,
                IsIntegrated = true,
                IntegrationDate = DateTime.Now,
                IntegrationCode = model.DocEntry.ToString(),
                IntegrationType = (int)TpFundTransIntegrationTypeEnum.Pago_recibido,
                PaymentDocEntry = model.DocEntry.ToString()
            });

            tpFund.TpFundTransac = mList;

            return tpFund;
        }

        public static TpFund find(int id)
        {
            var res = new TpFund();
            try
            {
                var uriBase = bTpFunds.GetUriBaseAddress();
                var restResponse = RestCall.makeRequest(uriBase.AbsoluteUri + "TpFund?id=" + id, Method.GET);
                if (restResponse.StatusCode == HttpStatusCode.OK)
                    res = new JavaScriptSerializer().Deserialize<TpFund>(restResponse.Content);
                //res = lista.FirstOrDefault(x => x.Id == id);
            }
            catch (Exception) { }

            return res;
        }



        public static TpFund castTPFundVMToTpAbono(Resultado model, Company company, string funcurr)
        {
            var tpFund = new TpFund();
            decimal monedalocal, monedaextranjero;
                       
            tpFund.TpFundName = model.NombreCliente + "-" + model.Alias;

            tpFund.Comments = model.Glosa_Operacion;
            tpFund.TpFundAmntFC = 0; // model.FCTransAmnt;
            tpFund.TpFundAmnt = 0; // model.TransAmnt;
            //tpFund.IdBPartner = model.IdBPartner;
            //tpFund.OrderCode = model.Codigoencargo;
            //tpFund.OrderName = model.Encargo;
            string employName = model.Alias;
            if (!string.IsNullOrEmpty(model.CardNameAbogado))
                employName = string.Join("-", new string[] { employName, model.CardNameAbogado });
            tpFund.EmployName = employName;
            tpFund.EmployEmail = model.E_Mail;
            
            tpFund.Balance = 0; // model.TransAmnt;
            tpFund.FundCurr = model.Moneda;

            tpFund.TpFundType = (int)TpFundTypeEnums.Abono_en_exceso;
            tpFund.Status = (int)TpFundStatusEnums.Aperturado;
            tpFund.StrUsFldVls_1 = model.planilla_ingreso;
            tpFund.StrUsFldVls_2 = model.planilla_fecha;

            //tpFund.CreatedAt = model.CreatedAt;
            //tpFund.IdCreaUser = model.IdCreaUser;
            //tpFund.IsDeleted = model.IsDeleted;
            if (funcurr == model.Moneda)
            {
                monedalocal = model.Total - model.MontoPagado;
                monedaextranjero = 0;
            }
            else
            {
                monedalocal = 0;
                monedaextranjero = Math.Round((model.Total / model.DocRate) - model.MontoPagadoFC, company.NumberDecimal);
            }

            var mList = new List<TpFundTransac>();
            mList.Add(new TpFundTransac()
            {
                IdCompany = company.Id,
                AccountCode = model.TransferAccount,
                TransDate = model.Fecha_Operacion,
                TransType = (int)TpFundTransTypeEnum.Abono,
                TransSubType = (int)TpFundTransSubTypeEnum.Apertura,
                PaymentMethod = (int)TpFundTransPaymentMethodEnum.Transferencia,
                OperationCode = model.TransferReference,
                TransCurr = model.Moneda,
                TransRate = model.DocRate,
                //moneda local
                Debit = model.Total - model.MontoPagado,
                Credit = 0,
                FCDebit = Math.Round(((model.Total) * (model.DocRate)) - model.MontoPagadoFC, company.NumberDecimal),
                FCCredit = 0,
                TransAmnt = monedalocal,
                FCTransAmnt = monedaextranjero,
                Comment = model.Glosa_Operacion,
                CreatedAt = DateTime.Today,
                IdCreaUser = 0,
                IsDeleted = false,
                IsIntegrated = true,
                IntegrationDate = DateTime.Now,
                IntegrationCode = model.DocEntry.ToString(),
                IntegrationType = (int)TpFundTransIntegrationTypeEnum.Pago_recibido,
                PaymentDocEntry = model.DocEntry.ToString()
            });

            tpFund.TpFundTransac = mList;

            return tpFund;
        }
    }
}
