using Newtonsoft.Json.Linq;
using RestSharp;
using SICER.EXT.TOSAP.Herramientas;
using SICER.EXT.TOSAP.Libreria.Dao;
using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.Enums.Domains;
using SICER.EXT.TOSAP.Libreria.Enums.Others;
using SICER.EXT.TOSAP.Libreria.Enums.SAP.ServiceLayer;
using SICER.EXT.TOSAP.Libreria.Extensions;
using SICER.EXT.TOSAP.Libreria.SAP.DIAPI;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Dao;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Exception;
using SICER.EXT.TOSAP.Libreria.SAP.XSEngine.XsMethods;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Script.Serialization;

namespace SICER.EXT.TOSAP.Procesos
{
    class MigrarProveedores
    {
        //static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public MigrarProveedores()
        {
            string methodName = "MigrarProveedores/MigrarProveedores";
            try
            {
                List<Company> companies = CompanyDAO.GetSICERCompanies();

                foreach (var company in companies)
                {
                    List<BPartner> bPartners = BPartnerDAO.GetPendentsBPartnerToSAP(company.Id);
                    if (bPartners == null || bPartners.Count <= 0) continue;

                    if (company.DBType == (int)BoDataServerTypes.dst_HANADB && company.IsMSSLocalization) // With ServiceLayer
                    {
                        using (var cnn = new ServiceLayerConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw))
                        {
                            foreach (var bPartner in bPartners)
                            {
                                CreateBusinessPartnerInSAP(company, bPartner, cnn);
                            }
                        }
                    }
                    else // With DI API
                    {
                        using (var cnn = new DIAPIConnection(company.SAPdbName, company.SAPdbUser, company.SAPdbPassw,
                        company.SAPuserDB, company.SAPpassDB, company.DBType, company.SAPdbServer, company.SAPLicenseServer))
                        {
                            foreach (var bPartner in bPartners)
                            {
                                CreateBusinessPartnerInSAP(company, bPartner, cnn);
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
        }

        private void CreateBusinessPartnerInSAP(Company company, BPartner bPartner, ServiceLayerConnection slc)
        {
            string methodName = "MigrarProveedores/CreateBusinessPartnerInSAP";
            BusinessPartners oBPartner;
            IRestResponse iResponse;
            JavaScriptSerializer js;
            string firstWTCode = string.Empty;
            List<BPWithholdingTaxCollection> taxCollection = new List<BPWithholdingTaxCollection>();
            BPWithholdingTaxCollection WTTax = null;
            ServiceActivity activity = null;

            bool bManualCardCode = true;
            try
            {
                if (string.IsNullOrEmpty(bPartner.CardCode))
                {
                    if (bPartner.Series.HasValue)
                    {
                        if (ValidateIsManualSerie(company, bPartner.Series.Value))
                        {
                            goto _defaultResolve;
                        }
                        else
                        {
                            bManualCardCode = false;
                            goto _continue;
                        }
                    }

                _defaultResolve:
                    bPartner.CardCode = (bPartner.CardType == "S" ? "P" : "C") + bPartner.LicTradNum;
                }

            _continue:
                iResponse = new BusinessPartnerDAO(slc).GetBusinessPartner(bPartner.CardCode);
                if (string.IsNullOrEmpty(bPartner.CardCode) || iResponse.StatusCode != HttpStatusCode.OK)
                {
                    oBPartner = new BusinessPartners();

                    if (bPartner.Series.HasValue) oBPartner.Series = bPartner.Series.Value;
                    if (bManualCardCode) oBPartner.CardCode = bPartner.CardCode;
                    oBPartner.CardName = bPartner.CardName;
                    if (!string.IsNullOrEmpty(bPartner.CardSubType) && bPartner.CardSubType == "F") oBPartner.CardForeignName = bPartner.CardName;
                    if (bPartner.GroupCode.HasValue) oBPartner.GroupCode = bPartner.GroupCode.Value;
                    oBPartner.Currency = "##";
                    oBPartner.FederalTaxID = bPartner.LicTradNum;
                    oBPartner.CardType = bPartner.CardType == "S" ? "cSupplier" : "cCustomer";
                    //Nuevo campo para definir las condiciones de pago
                    oBPartner.PayTermsGrpCode = bPartner.PaidMethod;

                    //oBPartner.PeymentMethodCode = "TRNSF_BCP_MN";

                    var payMeths = new BusinessPartnerXS().GetPaymentMethods(company.SAPdbName);
                    oBPartner.BPPaymentMethods = new List<BPPaymenthMethod>();

                    if (payMeths.success && payMeths.data.Length > 0)
                    {
                        for (int i = 0; i < payMeths.data.Length; i++)
                        {
                            oBPartner.BPPaymentMethods.Add(new BPPaymenthMethod
                            {
                                BPCode = bPartner.CardCode,
                                RowNumber = i.ToString(),
                                PaymentMethodCode = payMeths.data[i].PayMethCod
                            });
                        }
                    }

                    if (!string.IsNullOrEmpty(bPartner.Address))
                    {
                        var bPAddress = new BPAddresses();
                        bPAddress.AddressName = "Dirección fiscal";
                        bPAddress.AddressName2 = ""; // bPartner.Address.GetStringBySize(50);
                        if (bPartner.Address.Length > 50) bPAddress.AddressName3 = bPartner.Address.Substring(50, bPartner.Address.Length);
                        bPAddress.Country = bPartner.Country;
                        bPAddress.Street = bPartner.Address.GetStringBySize(50);
                        bPAddress.State = bPartner.StateCode;
                        bPAddress.County = bPartner.County;
                        bPAddress.City = bPartner.City;

                        oBPartner.BPAddresses = new List<BPAddresses>();
                        oBPartner.BPAddresses.Add(bPAddress);
                    }
                    else
                    {
                        var bPAddress = new BPAddresses();
                        bPAddress.AddressName = "Dirección fiscal";
                        bPAddress.AddressName2 = "";
                        bPAddress.Street = "-";
                        bPAddress.Country = "PE";
                        bPAddress.State = bPartner.StateCode;
                        bPAddress.County = bPartner.County;
                        bPAddress.City = bPartner.City;

                        oBPartner.BPAddresses = new List<BPAddresses>();
                        oBPartner.BPAddresses.Add(bPAddress);
                    }

                    oBPartner.U_MSSL_BEC = bPartner.U_MSSL_BEC.HasValue ? (bPartner.U_MSSL_BEC.Value == true ? "1" : "2") : "1"; // ESTADO DEL CONTRIBUYENTE
                    oBPartner.U_MSSL_BCC = bPartner.U_MSSL_BCC.HasValue ? (bPartner.U_MSSL_BCC.Value == true ? "1" : "2") : "1"; // CONDICIÓN DEL CONTRIBUYENTE
                    oBPartner.U_MSSL_BCD = bPartner.U_MSSL_BCD.HasValue ? (bPartner.U_MSSL_BCD.Value == true ? "1" : "2") : "1"; // CONDICIÓN DOMICILIARIA
                    oBPartner.U_MSSL_BAR = bPartner.U_MSSL_BAR.HasValue ? (bPartner.U_MSSL_BAR.Value == true ? "Y" : "N") : "N"; // AGENTE DE RETENCIÓN

                    if (bPartner.CardSubType == "F") // EXTRANJERO
                    {
                        oBPartner.U_MSSL_BTP = "SND"; // TIPO DE PERSONA: SUJETO NO DOMICILIADO
                        oBPartner.U_MSSL_BTD = "0"; // TIPO DE DOCUMENTO: OTROS TIPOS DE DOCUMENTOS
                                                    //oBPartner.U_MSSL_BAR = "N"; // AGENTE DE RETENCIÓN: NO
                        oBPartner.U_MSSL_BPH = "N"; // AGENTE DE PERCEPCIÓN HIDRO.: NO
                        oBPartner.U_MSSL_BVI = "N"; // AGENTE DE PERC. VENTAS INT.: NO
                        oBPartner.U_MSSL_BBC = "N"; // BUEN CONTRIBUYENTE: NO
                        oBPartner.U_MSSL_BEP = "N"; // ENTIDAD EXCEPTUADA DE PERCE.: NO
                        oBPartner.U_MSSL_BEC = "1"; // ESTADO DEL CONTRIBUYENTE : ACTIVO
                        oBPartner.U_MSSL_BCC = "1"; // CONDICIÓN DEL CONTRIBUYENTE: HABIDO
                        oBPartner.U_MSSL_BCD = "2"; // CONDICIÓN DOMICILIARIA : NO DOMICILIADO
                        oBPartner.U_MSSL_BCV = "0"; // CONVENIO : NINGUNO
                    }
                    else
                    {
                        oBPartner.U_MSSL_BTP = "TPJ"; // TIPO DE PERSONA: PERSONA JURÍDICA
                        oBPartner.U_MSSL_BTD = "6"; // TIPO DE DOCUMENTO: REGISTRO ÚNICO DE CONTRIBUYENTES
                    }

                    if (!(bPartner.U_MSSL_BAR ?? false))
                    {
                        var expensesWithRet = GetExpensesWithRet(company, bPartner);

                        foreach (var item in expensesWithRet)
                        {
                            if (string.IsNullOrEmpty(firstWTCode)) firstWTCode = item.Key;
                            WTTax = new BPWithholdingTaxCollection();
                            WTTax.BPCode = bPartner.CardCode;
                            WTTax.WTCode = item.Key;
                            taxCollection.Add(WTTax);
                        }
                        if (!string.IsNullOrEmpty(firstWTCode))
                        {
                            oBPartner.WTCode = firstWTCode;
                            oBPartner.SubjectToWithholdingTax = "Y"; // Service Layer: BoYesNoNoneEnum (boYES) en SAP actual, BoYesNoEnum (tYES) en versiones anteriores; "Y" es válido en ambos
                            oBPartner.BPWithholdingTaxCollection = taxCollection;
                        }
                    }

                    iResponse = new BusinessPartnerDAO(slc).CreateBusinessPartner(oBPartner);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
                    {
                        var errorDetails = new ExceptionHandler(iResponse.Content).ErrorMessage;
                        if (string.IsNullOrEmpty(errorDetails))
                        {
                            errorDetails = $"Error desconocido durante la creación del SN con Id {bPartner.Id}";
                        }

                        var errorMessage = $"[MigrarProveedores][ServiceLayer.Exception] (CreateBusinessPartner) :: {errorDetails}";

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Socio_de_negocio,
                            ObjectSubType = -1,
                            ObjectID = bPartner.Id,
                            ActivityCode = iResponse.StatusCode.ToString(),
                            ActivityMessage = errorMessage
                        };

                        throw new System.Exception(errorMessage);
                    }
                }
                else
                {
                    js = new JavaScriptSerializer();
                    oBPartner = js.Deserialize<BusinessPartners>(iResponse.Content);

                    bPartner.CardCode = oBPartner.CardCode;
                    bPartner.U_MSSL_BEC = !string.IsNullOrEmpty(oBPartner.U_MSSL_BEC) && (oBPartner.U_MSSL_BEC == "1") ? true : false;
                    bPartner.U_MSSL_BCC = !string.IsNullOrEmpty(oBPartner.U_MSSL_BCC) && (oBPartner.U_MSSL_BCC == "1") ? true : false;
                    bPartner.U_MSSL_BCD = !string.IsNullOrEmpty(oBPartner.U_MSSL_BCD) && (oBPartner.U_MSSL_BCD == "1") ? true : false;
                    bPartner.U_MSSL_BAR = !string.IsNullOrEmpty(oBPartner.U_MSSL_BAR) && (oBPartner.U_MSSL_BAR == "Y") ? true : false;

                    // Verificamos si tiene gastos si es agente de retención
                    if (!(bPartner.U_MSSL_BAR ?? false))
                    {
                        var expensesWithRet = GetExpensesWithRet(company, bPartner);

                        foreach (var item in expensesWithRet)
                        {
                            bool already = (from bp in oBPartner.BPWithholdingTaxCollection
                                            where bp.WTCode == item.Key
                                            select bp).Any();

                            if (!already)
                            {
                                WTTax = new BPWithholdingTaxCollection();
                                WTTax.BPCode = oBPartner.CardCode;
                                WTTax.WTCode = item.Key;
                                taxCollection.Add(WTTax);
                            }
                        }

                        if (taxCollection.Count > 0)
                        {
                            var originalList = oBPartner.BPWithholdingTaxCollection;
                            originalList.AddRange(taxCollection);

                            if (oBPartner.WTCode == null) oBPartner.WTCode = originalList.First().WTCode;
                            oBPartner.SubjectToWithholdingTax = "Y"; // Service Layer: BoYesNoNoneEnum (boYES) en SAP actual, BoYesNoEnum (tYES) en versiones anteriores; "Y" es válido en ambos
                            oBPartner.BPWithholdingTaxCollection = originalList;
                        }
                    }

                    iResponse = new BusinessPartnerDAO(slc).UpdateBusinessPartner(oBPartner);
                    if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.NoContent)
                    {
                        var errorDetails = new ExceptionHandler(iResponse.Content).ErrorMessage;
                        if (string.IsNullOrEmpty(errorDetails))
                        {
                            errorDetails = $"Error desconocido durante la actualización del SN con Id {bPartner.Id}";
                        }

                        var errorMessage = $"[MigrarProveedores][ServiceLayer.Exception] (UpdateBusinessPartner) :: {errorDetails}";

                        activity = new ServiceActivity()
                        {
                            IdCompany = company.Id,
                            ActivityType = (int)ActivityTypeEnum.Error,
                            ObjectType = (int)ActivityObjectTypeEnum.Socio_de_negocio,
                            ObjectSubType = -1,
                            ObjectID = bPartner.Id,
                            ActivityCode = iResponse.StatusCode.ToString(),
                            ActivityMessage = errorMessage
                        };

                        throw new System.Exception(errorMessage);
                    }
                }

                bPartner.IsIntegrated = true;
                bPartner.IntegrationDate = DateTime.Today;

                BPartnerDAO.UpdateBPartner(bPartner);

                //bPartner = BPartnerDAO.UpdateBPartner(bPartner);

                return;
            }
            catch (Exception ex)
            {
                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Socio_de_negocio,
                        ObjectSubType = -1,
                        ObjectID = bPartner.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = ex.Message
                    };
                }

                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                try
                {
                    if (activity != null) ActivityDAO.CreateActivity(activity);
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
                        msg = "Error desconocido durante el proceso CreateBusinessPartnerInSAP. ";
                    }


                    Logger.LoggerInstance().LogError(we, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                }
                catch (Exception ex)
                {
                    Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                }
            }
        }

        private void CreateBusinessPartnerInSAP(Company company, BPartner bPartner, DIAPIConnection cnn)
        {
            string methodName = "MigrarProveedores/CreateBusinessPartnerInSAP";
            SAPbobsCOM.BusinessPartners oBPartner;
            oBPartner = (SAPbobsCOM.BusinessPartners)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oBusinessPartners);

            string firstWTCode = string.Empty, url = string.Empty;
            ServiceActivity activity = null;

            bool bManualCardCode = true;
            try
            {
                if (string.IsNullOrEmpty(bPartner.CardCode))
                {
                    if (bPartner.Series.HasValue)
                    {
                        if (ValidateIsManualSerie(company, bPartner.Series.Value))
                        {
                            goto _defaultResolve;
                        }
                        else
                        {
                            bManualCardCode = false;
                            goto _continue;
                        }
                    }

                _defaultResolve:
                    bPartner.CardCode = (bPartner.CardType == "S" ? "P" : "C") + bPartner.LicTradNum;
                }

            _continue:
                if (string.IsNullOrEmpty(bPartner.CardCode) || !oBPartner.GetByKey(bPartner.CardCode))
                {
                    if (bPartner.Series.HasValue) oBPartner.Series = bPartner.Series.Value;
                    if (bManualCardCode) oBPartner.CardCode = bPartner.CardCode;
                    oBPartner.CardName = bPartner.CardName;
                    if (!string.IsNullOrEmpty(bPartner.CardSubType) && bPartner.CardSubType == "F") oBPartner.CardForeignName = bPartner.CardName;
                    if (bPartner.GroupCode.HasValue) oBPartner.GroupCode = bPartner.GroupCode.Value;
                    oBPartner.Currency = "##";
                    oBPartner.FederalTaxID = bPartner.LicTradNum;
                    oBPartner.CardType = bPartner.CardType == "S" ? SAPbobsCOM.BoCardTypes.cSupplier : SAPbobsCOM.BoCardTypes.cCustomer;

                    if (!string.IsNullOrEmpty(bPartner.Address))
                    {
                        oBPartner.Addresses.AddressName = "Dirección fiscal";
                        oBPartner.Addresses.AddressName2 = bPartner.Address.GetStringBySize(50);
                        if (bPartner.Address.Length > 50) oBPartner.Addresses.AddressName3 = bPartner.Address.Substring(50, bPartner.Address.Length);
                        oBPartner.Addresses.Country = bPartner.Country;
                        oBPartner.Addresses.State = bPartner.StateCode;
                        oBPartner.Addresses.County = bPartner.County;
                        oBPartner.Addresses.City = bPartner.City;

                        oBPartner.Addresses.Add();
                    }

                    if (company.IsMSSLocalization)
                    {
                        oBPartner.UserFields.Fields.Item("U_MSSL_BEC").Value = bPartner.U_MSSL_BEC.HasValue ? (bPartner.U_MSSL_BEC.Value == true ? "1" : "2") : "1"; // ESTADO DEL CONTRIBUYENTE
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCC").Value = bPartner.U_MSSL_BCC.HasValue ? (bPartner.U_MSSL_BCC.Value == true ? "1" : "2") : "1"; // CONDICIÓN DEL CONTRIBUYENTE
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCD").Value = bPartner.U_MSSL_BCD.HasValue ? (bPartner.U_MSSL_BCD.Value == true ? "1" : "2") : "1"; // CONDICIÓN DOMICILIARIA
                        oBPartner.UserFields.Fields.Item("U_MSSL_BAR").Value = bPartner.U_MSSL_BAR.HasValue ? (bPartner.U_MSSL_BAR.Value == true ? "Y" : "N") : "N"; // AGENTE DE RETENCIÓN

                        if (bPartner.CardSubType == "F") // EXTRANJERO
                        {
                            oBPartner.UserFields.Fields.Item("U_MSSL_BTP").Value = "SND"; // TIPO DE PERSONA: SUJETO NO DOMICILIADO
                            oBPartner.UserFields.Fields.Item("U_MSSL_BTD").Value = "0"; // TIPO DE DOCUMENTO: OTROS TIPOS DE DOCUMENTOS
                            //oBPartner.UserFields.Fields.Item("U_MSSL_BAR").Value = "N"; // AGENTE DE RETENCIÓN: NO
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

                            if (bPartner.CardSubType == "F") // EXTRANJERO
                            {
                                oBPartner.UserFields.Fields.Item("U_BPP_BPTP").Value = "SND"; // TIPO DE PERSONA: SUJETO NO DOMICILIADO
                                oBPartner.UserFields.Fields.Item("U_BPP_BPTD").Value = "0"; // TIPO DE DOCUMENTO: OTROS TIPOS DE DOCUMENTOS                                                                                           
                                oBPartner.UserFields.Fields.Item("U_BKS_BC").Value = "N"; // BUEN CONTRIBUYENTE: NO
                                oBPartner.UserFields.Fields.Item("U_MSSL_BEC").Value = "1"; // ESTADO DEL CONTRIBUYENTE : ACTIVO
                                oBPartner.UserFields.Fields.Item("U_MSSL_BCC").Value = "1"; // CONDICIÓN DEL CONTRIBUYENTE: HABIDO
                                oBPartner.UserFields.Fields.Item("U_MSSL_BCD").Value = "2"; // CONDICIÓN DOMICILIARIA : NO DOMICILIADO
                            }
                        }
                    }

                    if (!(bPartner.U_MSSL_BAR ?? false))
                    {
                        var expensesWithRet = GetExpensesWithRet(company, bPartner);

                        foreach (var item in expensesWithRet)
                        {
                            if (string.IsNullOrEmpty(firstWTCode)) firstWTCode = item.Key;

                            oBPartner.BPWithholdingTax.WTCode = item.Key;
                            oBPartner.BPWithholdingTax.Add();
                        }
                        if (!string.IsNullOrEmpty(firstWTCode))
                        {
                            oBPartner.WTCode = firstWTCode;
                            oBPartner.SubjectToWithholdingTax = SAPbobsCOM.BoYesNoNoneEnum.boYES; /*BoYesNoEnum.tYES;*/
                        }
                    }

                    if (oBPartner.Add() != 0)
                    {
                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                        errorMessage = $"[MigrarProveedores][DI.API.Exception] (CreateBusinessPartner) :: [{errorCode}] {errorMessage}";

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
                else
                {
                    oBPartner.CardCode = bPartner.CardCode;
                    oBPartner.CardName = bPartner.CardName;
                    oBPartner.CardType = bPartner.CardType == "S" ? SAPbobsCOM.BoCardTypes.cSupplier : SAPbobsCOM.BoCardTypes.cCustomer;
                    oBPartner.FederalTaxID = bPartner.LicTradNum;


                    if (company.IsMSSLocalization)
                    {
                        oBPartner.UserFields.Fields.Item("U_MSSL_BEC").Value = bPartner.U_MSSL_BEC.HasValue ? (bPartner.U_MSSL_BEC.Value == true ? "1" : "2") : "1";
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCC").Value = bPartner.U_MSSL_BCC.HasValue ? (bPartner.U_MSSL_BCC.Value == true ? "1" : "2") : "1";
                        oBPartner.UserFields.Fields.Item("U_MSSL_BCD").Value = bPartner.U_MSSL_BCD.HasValue ? (bPartner.U_MSSL_BCD.Value == true ? "1" : "2") : "1";
                        oBPartner.UserFields.Fields.Item("U_MSSL_BAR").Value = bPartner.U_MSSL_BAR.HasValue ? (bPartner.U_MSSL_BAR.Value == true ? "Y" : "N") : "N";
                    }
                    else
                    {
                        if (long.Parse(company.CompanyCod) == (long)SicerProjectsEnums.SICER_RASH)
                        {
                            oBPartner.UserFields.Fields.Item("U_MSSL_BEC").Value = bPartner.U_MSSL_BEC.HasValue ? (bPartner.U_MSSL_BEC.Value == true ? "1" : "2") : "1";
                            oBPartner.UserFields.Fields.Item("U_MSSL_BCC").Value = bPartner.U_MSSL_BCC.HasValue ? (bPartner.U_MSSL_BCC.Value == true ? "1" : "2") : "1";
                            oBPartner.UserFields.Fields.Item("U_MSSL_BCD").Value = bPartner.U_MSSL_BCD.HasValue ? (bPartner.U_MSSL_BCD.Value == true ? "1" : "2") : "1";
                            oBPartner.UserFields.Fields.Item("U_MSS_AR").Value = bPartner.U_MSSL_BAR.HasValue ? (bPartner.U_MSSL_BAR.Value == true ? "Y" : "N") : "N"; // AGENTE DE RETENCIÓN
                        }
                    }

                    if (!(bPartner.U_MSSL_BAR ?? false))
                    {
                        var expensesWithRet = GetExpensesWithRet(company, bPartner);

                        foreach (var item in expensesWithRet)
                        {
                            bool already = false;
                            for (int i = 0; i < oBPartner.BPWithholdingTax.Count; i++)
                            {
                                oBPartner.BPWithholdingTax.SetCurrentLine(i);
                                if (oBPartner.BPWithholdingTax.WTCode == item.Key)
                                {
                                    already = true;
                                }
                            }

                            if (!already)
                            {
                                if (string.IsNullOrEmpty(firstWTCode)) firstWTCode = item.Key;

                                oBPartner.BPWithholdingTax.WTCode = item.Key;
                                oBPartner.BPWithholdingTax.Add();
                            }
                        }
                        if (!string.IsNullOrEmpty(firstWTCode))
                        {
                            oBPartner.WTCode = firstWTCode;
                            oBPartner.SubjectToWithholdingTax = /*SAPbobsCOM.BoYesNoEnum.tYES;*/ SAPbobsCOM.BoYesNoNoneEnum.boYES;
                        }
                    }

                    if (oBPartner.Update() != 0)
                    {
                        cnn.oCompany.GetLastError(out int errorCode, out string errorMessage);
                        errorMessage = $"[MigrarProveedores][DI.API.Exception] (UpdateBusinessPartner) :: [{errorCode}] {errorMessage}";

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

                bPartner.IsIntegrated = true;
                bPartner.IntegrationDate = DateTime.Now;

                BPartnerDAO.UpdateBPartner(bPartner);

                //bPartner = BPartnerDAO.UpdateBPartner(bPartner);
            }
            catch (Exception ex)
            {
                if (activity == null)
                {
                    activity = new ServiceActivity()
                    {
                        IdCompany = company.Id,
                        ActivityType = (int)ActivityTypeEnum.Error,
                        ObjectType = (int)ActivityObjectTypeEnum.Socio_de_negocio,
                        ObjectSubType = -1,
                        ObjectID = bPartner.Id,
                        ActivityCode = "-9999",
                        ActivityMessage = ex.Message
                    };
                }

                Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
            }
            finally
            {
                try
                {
                    if (activity != null) ActivityDAO.CreateActivity(activity);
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
                        msg = "Error desconocido durante el proceso CreateBusinessPartnerInSAP. ";
                    }


                    Logger.LoggerInstance().LogError(we, methodName, string.Empty,
                     Environment.MachineName, string.Empty);
                }
                catch (Exception ex)
                {
                    Logger.LoggerInstance().LogError(ex, methodName, string.Empty,
                    Environment.MachineName, string.Empty);
                }

                cnn.ReleaseComObject(oBPartner);
                oBPartner = null;
            }
        }

        private static IEnumerable<IGrouping<string, Expense>> GetExpensesWithRet(Company company, BPartner bPartner)
        {
            var expenses = ExpenseDAO.GetExpenses(idCompany: company.Id.ToString(), idBPartner: bPartner.Id.ToString(), status: ExpenseStatusEnum.Aprobado.ToString("d"));

            var expensesWithRet = from e in expenses
                                  where (e.RetCode ?? "") != string.Empty
                                  group e by e.RetCode;
            return expensesWithRet;
        }

        private bool ValidateIsManualSerie(Company company, int series)
        {
            // Validamos si la serie es manual
            if (company.DBType == (int)BoDataServerTypes.dst_HANADB)
            {
                var config = new SeriesXS().GetSeries(company.SAPdbName, series.ToString());
                if (config != null && config.data != null && config.data.Length == 0)
                {
                    return false;
                }
                return config.data[0].IsManual == "Y";
            }
            else
            {
                //var url = SICER.COMMON.UriColl.ASL.aODataSAPApi.GetUriBaseAddress_oDATA().AbsoluteUri;
                string url = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.SAPApiOData");

                url += string.Format("/Series/{0}?$select=IsManual", series);
                var config = JObject.Parse(Libreria.Helpers.ApiHelper.Get(url));
                return (string)config["IsManual"] == "Y";
            }
        }
    }
}

internal class SvrException
{
    public string Capa { get; set; }
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
}
