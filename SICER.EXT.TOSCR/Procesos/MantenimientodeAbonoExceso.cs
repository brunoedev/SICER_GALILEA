using Newtonsoft.Json;
using RestSharp;
using SICER.COMMON.Dao;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.Domains;
using SICER.COMMON.Enums.Others;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.Tools;
using SICER.COMMON.UriColl.ASL;
using SICER.COMMON.UriColl.OSL;
using SICER.EXT.TOSCR.Dao;
using SICER.EXT.TOSCR.DAO;
using SICER.EXT.TOSCR.Herramientas;
using SICER.EXT.TOSCR.Modelo;
using SICER.EXT.TOSCR.Services_Layer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace SICER.EXT.TOSCR.Procesos
{
    class MantenimientodeAbonoExceso
    {
        public MantenimientodeAbonoExceso()
        {
            string method = string.Empty;

            string _url = aSAPXSEngine.GetUriBaseAddress().ToString();

            var uriBase = oFunds.GetUriBaseAddress();
            string sql1 = "";
            string Actualizarfondo = "IncomingPayments";


            oFunds.GetMethodTemplate(oFundMethodEnum.RegisterTpFund, out method);
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    if (!company.ActTpFundMaint) continue;

                    var key = SicerSecurityHelper.GenerateKeyCredentials(company);
                    var SAPCredentials = CompanyDAO.GetCompanySAPCredentials(company.Id, key);

                    var money = CurrencyDAO.GetMainCurrency(company.Id);
                    ConfigLogic logicConfig = new ConfigLogic();
                    var objLogin = logicConfig.GetLoginSL(SAPCredentials.SAPdbName, SAPCredentials.SAPdbUser, SAPCredentials.SAPdbPassw);

                    var ipSL = aSAPServiceLayer.GetUriBaseAddress().ToString();
                    string SessionId = string.Empty, RouteId = string.Empty;
                    var error = new ResponseErrorModelSL();
                    var responseLogin = S_Layer.RequestSL<LoginRespuestaSl>(ipSL, S_Layer.LOGIN, Method.POST, HttpStatusCode.OK,
                    ref SessionId, ref RouteId, out error, objLogin);

                    if (responseLogin != null)
                    {
                        var query = S_Layer.FondoAbono;
                        if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                        {
                            query += " and U_MSS_WRE_Migrado  eq 'N'";
                        }
                        // obtengo lista 1
                        var Fondo = S_Layer.listafondo(ipSL, query, Method.GET, HttpStatusCode.OK,
                                   ref SessionId, ref RouteId, out error);

                        if (Fondo.Count == 0)
                        {
                            continue;
                        }

                        // obtengo lista 2
                        var Abogado = S_Layer.listasocio(ipSL, S_Layer.Abogados, Method.GET, HttpStatusCode.OK,
                            ref SessionId, ref RouteId, out error);
                        
                        var result = (from F in Fondo
                                      join A in Abogado
                                      on F.U_MSS_ABOR equals A.AliasName
                                      select (new Resultado
                                      {
                                          DocEntry = F.DocEntry,
                                          CodigoCliente = F.CardCode,
                                          NombreCliente = F.CardName,
                                          Moneda = F.DocCurrency,
                                          TipoCambio = F.CashSum,
                                          Abogado = A.CardCode,
                                          CardNameAbogado = A.CardName,
                                          Total = F.TransferSum,
                                          Banco = F.BankAccount,
                                          Fecha_Operacion = F.TaxDate,
                                          Glosa_Operacion = F.JournalRemarks,
                                          E_Mail = A.EmailAddress,
                                          planilla_ingreso = F.U_MSS_CDPL,
                                          planilla_fecha = F.U_MSS_FCPL,
                                          TransferReference = F.TransferReference,
                                          TransferAccount = F.TransferAccount,
                                          ControlAccount = F.ControlAccount,
                                          Alias = A.AliasName,
                                          DocRate = F.DocRate,
                                          MontoPagado = F.PaymentInvoices.Sum(i => i.SumApplied),
                                          MontoPagadoFC = F.PaymentInvoices.Sum(i => i.AppliedFC)
                                      })
                                   ).ToList();
                                         
                        foreach (var FON in result)
                        {
                            var policies = PolicyDAO.GetPolicies(idCompany: company.Id.ToString(), type: "F",
                                                                 account: FON.ControlAccount, currency: FON.Moneda);
                            var policy = policies != null ? policies.FirstOrDefault() : null;
                            if (policy == null)
                            {
                                continue;
                            }

                            BPartner bPartner = SocioNegocio.findByCardCode(FON.CodigoCliente);
                            if (bPartner == null)
                            {
                                bPartner = SocioNegocio.castBPXSToBPartner(SocioNegocio.buscarXS(_url, SAPCredentials.SAPdbName, FON.CodigoCliente));
                                bPartner.CreatedAt = DateTime.Now;
                                bPartner.IdCreaUser = 0;
                                bPartner.IdCompany = company.Id;
                                bPartner.IsIntegrated = true;
                                bPartner.IsDeleted = false;
                                bPartner.IntegrationDate = DateTime.Now;
                                bPartner = SocioNegocio.crearBP(bPartner);
                            }

                            if (bPartner != null)
                            {
                                var objtpfund = tpfund.castTPFundVMToTpAbono(FON, company, money.CurrCode);

                                if (money.CurrCode == FON.Moneda)
                                {
                                    objtpfund.TpFundAmnt = FON.Total - FON.MontoPagado;
                                    objtpfund.TpFundAmntFC = 0;

                                }
                                else
                                {
                                    objtpfund.TpFundAmnt = 0;
                                    objtpfund.TpFundAmntFC = Math.Round(((FON.Total / FON.DocRate) - FON.MontoPagadoFC), company.NumberDecimal);
                                }
                                objtpfund.IdCompany = company.Id;
                                objtpfund.CreatedAt = DateTime.Now;
                                objtpfund.IdCreaUser = 0;
                                objtpfund.IsDeleted = false;
                                objtpfund.IdBPartner = bPartner.Id;

                                objtpfund.IdPolicy = policy.Id;
                                objtpfund.AccountCode = policy.AcctCode;
                                objtpfund.Status = (int)TpFundStatusEnums.Aperturado;

                                var r = RestCall.makeWebRequest(uriBase, method, "tpFund", objtpfund);
                                if (r.success)
                                {
                                    var tpfundobj = JsonConvert.DeserializeObject<TpFund>(r.respuesta);
                                    tpfundobj = tpfund.find(int.Parse(tpfundobj.Id.ToString()));

                                    sql1 = Actualizarfondo + "(" + FON.DocEntry + ")";
                                    Objactualizar obj = new Objactualizar();
                                    if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_REM)
                                    {
                                        obj.U_MSS_WRE_Migrado = "Y";
                                    }

                                    obj.U_SCR_MGD = "Y";
                                    obj.U_MSS_NROPF = tpfundobj.TpFundCode;
                                    //sistemas

                                    var Actualizar = S_Layer.RequestSL<LoginRespuestaSl>(ipSL, sql1, Method.PATCH, HttpStatusCode.OK,
                                           ref SessionId, ref RouteId, out error, obj);
                                }
                                else
                                {

                                }
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {

                Console.WriteLine("" + ex.Message);
            }
        }
    }
}
