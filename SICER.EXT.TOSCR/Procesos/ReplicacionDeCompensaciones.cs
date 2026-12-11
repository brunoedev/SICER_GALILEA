using log4net;
using SICER.EXT.TOSCR.Libreria.Dao;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.Others;
using SICER.EXT.TOSCR.Libreria.Helpers;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.SharedModels;
using SICER.EXT.TOSCR.Libreria.SAP.XSEngine.XsMethods;

using SICER.EXT.TOSCR.Herramientas;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Configuration;

namespace SICER.EXT.TOSCR.Procesos
{
    class ReplicacionDeCompensaciones : Useful
    {
        private string msg;
        public ReplicacionDeCompensaciones()
        {
            string methodName = "ReplicacionDeCompensaciones/ReplicacionDeCompensaciones";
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
                            ReplicarCompensaciones(slc, company);
                        }
                    }
                    else
                    {
                        // TODO : ReplicacionDeCompensaciones DI API
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);                
            }
            finally
            {
                msg = ("[ControlDeCuentasPorPagar] Operación finalizada.");               
            }
        }

        private void ReplicarCompensaciones(ServiceLayerConnection slc, Company company)
        {
            string methodName = "ReplicacionDeCompensaciones/ReplicarCompensaciones";
            JavaScriptSerializer js;
            TpFundTransac tpFundTransac;
            TpFund tpFund;
            _SCR_OITR record;
            try
            {
                var data = GetPendingInternalReconciliations(company);

                foreach (var item in data)
                {
                    msg = string.Empty;
                    tpFundTransac = null;
                    record = null;
                    try
                    {
                        var search = TpFundDAO.GetTpFunds(tpFundCode: item.TpFundCode);
                        if (search == null || search.Count == 0)
                        {
                            msg = (" No se ha podido recuperar el fondo con código '" + item.TpFundCode + "'. Operación finalizada.");

                            throw new Exception(msg);
                        }

                        tpFund = search.FirstOrDefault();
                        tpFundTransac = new TpFundTransac()
                        {
                            IdCompany = company.Id,
                            IdTpFund = tpFund.Id,
                            AccountCode = item.Account,
                            TransCurr = item.FrgnCurr ?? company.MainCurrency,
                            TransDate = item.ReconDate,
                            TransType = (int)TpFundTransTypeEnum.Cargo,
                            TransSubType = (int)TpFundTransSubTypeEnum.Compensación,
                            PaymentMethod = (int)TpFundTransPaymentMethodEnum.Ninguno,
                            OperationCode = item.ReconNum.ToString(),
                            Credit = decimal.Parse(item.ReconSum),
                            FCCredit = decimal.Parse(item.ReconSumFC),
                            TransAmnt = decimal.Parse(item.ReconSum),
                            FCTransAmnt = decimal.Parse(item.ReconSumFC),
                            TransRate = (item.FrgnCurr ?? company.MainCurrency) != company.MainCurrency ? GetCurrencyRate(slc, item.FrgnCurr, item.ReconDate) : 0,
                            IdCreaUser = 0,
                            IsIntegrated = true,
                            IntegrationDate = DateTime.Now,
                            IntegrationCode = item.ReconNum.ToString(),
                            IntegrationType = (int)TpFundTransIntegrationTypeEnum.Reconciliación_interna,
                            IsDeleted = false,
                        };

                        record = new _SCR_OITR()
                        {
                            Code = item.ReconNum.ToString(),
                            Name = item.ReconNum.ToString(),
                            U_SCR_RCN = item.ReconNum.ToString(),
                            U_SCR_COD = "0",
                            U_SCR_MSJ = "OK - " + item.TpFundCode,
                            U_SCR_EST = "1",
                        };

                    }
                    catch (Exception ex)
                    {
                        record = new _SCR_OITR()
                        {
                            Code = item.ReconNum.ToString(),
                            Name = item.ReconNum.ToString(),
                            U_SCR_RCN = item.ReconNum.ToString(),
                            U_SCR_COD = "-9999",
                            U_SCR_MSJ = ex.Message,
                            U_SCR_EST = "1",
                        };
                    }
                    finally
                    {
                        try
                        {
                            if (record != null) new SCR_OITR_DAO(slc).AddRecord(record);
                            if (tpFundTransac != null) TpFundTransacDAO.RegisterTpFundTransac(tpFundTransac);
                        }
                        catch (WebException we)
                        {
                            Logger.LoggerInstance().LogError(we, methodName, string.Empty, Environment.MachineName, string.Empty);
                            HttpStatusCode httpStCode = ((HttpWebResponse)we.Response).StatusCode;
                            StreamReader reader = new StreamReader(we.Response.GetResponseStream());
                            js = new JavaScriptSerializer();
                            SrvException error = js.Deserialize<SrvException>(reader.ReadToEnd());

                            if (error != null)
                            {
                                msg = ($"[{error.Capa}.Exception] (RegisterTpFundTransac) Message: {error.Descripcion}.");
                            }
                            else
                            {
                                msg = ($" (RegisterTpFundTransac) Message: Error mientras se creaba el TpFundTransac para la reconciliación N°. {item.ReconNum}");
                            }                          
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty, Environment.MachineName, string.Empty);
            }
        }

        private List<GetSAPPendingInternalReconciliationsData> GetPendingInternalReconciliations(Company company )
        {
            var result = new List<GetSAPPendingInternalReconciliationsData>();

            if (company.DBType == (int)BoDataServerTypes.dst_HANADB)
            {
                result = new InternalReconciliationsXS().GetPendingInternalReconciliations(company.SAPdbName);
            }
            else
            {
                //string url = COMMON.UriColl.ASL.aODataSAPApi.GetUriBaseAddress_API().AbsoluteUri;
                string url = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData") + "ApiSb1/";
                url += "InternalReconciliations/GetPending";
                result = (List<GetSAPPendingInternalReconciliationsData>)ApiHelper.Get(url, typeof(List<GetSAPPendingInternalReconciliationsData>));
            }              

            return result;
        }
    }
}
