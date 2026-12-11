using RestSharp;
using SICER.COMMON.Dao;
using SICER.COMMON.Domains;
using SICER.COMMON.UriColl.ASL;
using SICER.EXT.TOSCR.Herramientas;
using SICER.EXT.TOSCR.Services_Layer;
using System;
using System.Collections.Generic;
using System.Net;

namespace SICER.EXT.TOSCR.Procesos
{
    class ActualizacionDeFondosDeCliente
    {
        public ActualizacionDeFondosDeCliente()
        {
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
                        // obtengo lista 1
                        var Fondocancelados = S_Layer.listafondocancelados(ipSL, S_Layer.FondoProvisionalcancelados, Method.GET, HttpStatusCode.OK,
                                   ref SessionId, ref RouteId, out error);

                        if (Fondocancelados.Count == 0)
                        {
                            continue;
                        }

                        foreach (var FON in Fondocancelados)
                        {
                            // RECORRER LA LISTA
                            // BUSCAR EN SICER EL REGISTRO DEL FONDO
                            // actualizar el estado  a anulado 
                            // pasar al asiguiente registro de sap

                            var listatpfund = TpFundDAO.GetTpFunds(tpFundCode: FON.U_MSS_NROPF);
                            if (listatpfund != null)
                            {
                                var tpfund = listatpfund[0];
                                if (tpfund != null)
                                {

                                    TpFundDAO.DeleteTpFund(tpfund);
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
