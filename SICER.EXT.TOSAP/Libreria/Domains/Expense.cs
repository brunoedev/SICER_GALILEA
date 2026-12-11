using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class Expense_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public Nullable<int> IdExpReport { get; set; }
        [DataMember]
        public Nullable<int> IdFundRefund { get; set; }
        [DataMember]
        public Nullable<int> IdTpFund { get; set; }
        [DataMember]
        public Nullable<int> IdBPartner { get; set; }
        [DataMember]
        public int IdCategory { get; set; }
        [DataMember]
        public string ExpenseAccount { get; set; }
        [DataMember]
        public int Status { get; set; }
        [DataMember]
        public int StatusSAP { get; set; }
        [DataMember]
        public string DocType { get; set; }
        [DataMember]
        public int DocSubType { get; set; }
        [DataMember]
        public string FolioPref { get; set; }
        [DataMember]
        public string FolioNum { get; set; }
        [DataMember]
        public System.DateTime DocDate { get; set; }
        [DataMember]
        public string Comments { get; set; }
        [DataMember]
        public string StartingPoint { get; set; }
        [DataMember]
        public string ArrivalPoint { get; set; }
        [DataMember]
        public string Currency { get; set; }
        [DataMember]
        public Nullable<decimal> ExchRate { get; set; }
        [DataMember]
        public Nullable<decimal> ExchRateSC { get; set; }
        [DataMember]
        public decimal NetAmount { get; set; }
        [DataMember]
        public decimal NetAmountFC { get; set; }
        [DataMember]
        public decimal NetAmountSC { get; set; }
        [DataMember]
        public string TaxCode { get; set; }
        [DataMember]
        public string TaxName { get; set; }
        [DataMember]
        public Nullable<decimal> TaxAmount { get; set; }
        [DataMember]
        public Nullable<decimal> TaxAmountFC { get; set; }
        [DataMember]
        public Nullable<decimal> OthrTaxAmnt { get; set; }
        [DataMember]
        public Nullable<decimal> OthrTaxAmntFC { get; set; }
        [DataMember]
        public Nullable<decimal> OthrTaxAmntSC { get; set; }
        [DataMember]
        public string RetCode { get; set; }
        [DataMember]
        public string RetName { get; set; }
        [DataMember]
        public string RetCategory { get; set; }
        [DataMember]
        public string RetBaseType { get; set; }
        [DataMember]
        public Nullable<decimal> RetAmount { get; set; }
        [DataMember]
        public Nullable<decimal> RetAmountFC { get; set; }
        [DataMember]
        public Nullable<decimal> DocTotalIn { get; set; }
        [DataMember]
        public Nullable<decimal> DocTotalInFC { get; set; }
        [DataMember]
        public Nullable<decimal> DocTotalInSC { get; set; }
        [DataMember]
        public Nullable<bool> IsDetraction { get; set; }
        [DataMember]
        public string DetGroup { get; set; }
        [DataMember]
        public Nullable<decimal> DetPercent { get; set; }
        [DataMember]
        public Nullable<bool> IsAutoDet { get; set; }
        [DataMember]
        public Nullable<decimal> DetAmount { get; set; }
        [DataMember]
        public Nullable<decimal> DetAmountFC { get; set; }
        [DataMember]
        public decimal DocTotal { get; set; }
        [DataMember]
        public decimal DocTotalFC { get; set; }
        [DataMember]
        public decimal DocTotalSC { get; set; }
        [DataMember]
        public decimal SumApplied { get; set; }
        [DataMember]
        public decimal AppliedFC { get; set; }
        [DataMember]
        public decimal AppliedSC { get; set; }
        [DataMember]
        public Nullable<bool> IsReimbrsble { get; set; }
        [DataMember]
        public Nullable<int> NbrFiles { get; set; }
        [DataMember]
        public string CostCntr1 { get; set; }
        [DataMember]
        public string CostCntr2 { get; set; }
        [DataMember]
        public string CostCntr3 { get; set; }
        [DataMember]
        public string CostCntr4 { get; set; }
        [DataMember]
        public string CostCntr5 { get; set; }
        [DataMember]
        public string Project { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_1 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_2 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_3 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_4 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_5 { get; set; }
        [DataMember]
        public string StrUsFldVls_1 { get; set; }
        [DataMember]
        public string StrUsFldVls_2 { get; set; }
        [DataMember]
        public string StrUsFldVls_3 { get; set; }
        [DataMember]
        public string StrUsFldVls_4 { get; set; }
        [DataMember]
        public string StrUsFldVls_5 { get; set; }
        [DataMember]
        public string StrUsFldVls_6 { get; set; }
        [DataMember]
        public string StrUsFldVls_7 { get; set; }
        [DataMember]
        public string StrUsFldVls_8 { get; set; }
        [DataMember]
        public string StrUsFldVls_9 { get; set; }
        [DataMember]
        public string StrUsFldVls_10 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_1 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_2 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_3 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_4 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_5 { get; set; }
        [DataMember]
        public bool IsIntegrated { get; set; }
        [DataMember]
        public Nullable<System.DateTime> IntegrationDate { get; set; }
        [DataMember]
        public string IntegrationCode { get; set; }
        [DataMember]
        public Nullable<int> IntegrationType { get; set; }
        [DataMember]
        public string PaymentDocEntry { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public int IdCreaUser { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }


        //Mejora Nº1 Habilitar campo Tipo de Gasto - Classificación Bienes/Servicios Adq. 
        [DataMember]
        public int ExpType { get; set; }
        //Mejora Nº3 Habilitar campo Tipo de Boleto Aéreo
        [DataMember]
        public Nullable<int> AirTicketType { get; set; }
        //Mejora Nº6 Habilitar campo Fecha de Contabilización
        [DataMember]
        public DateTime? DocAccDate { get; set; }

        [DataMember]
        public Nullable<bool> HasPlacticBagTax { get; set; }
        [DataMember]
        public Nullable<decimal> PlasticBagTaxAmmount { get; set; }
        [DataMember]
        public Nullable<decimal> PlasticBagValue { get; set; }
        //[2022/07/19][RLAZARO2] - MEJORA #40: REGISTRO DE GASTOS-REGISTRO DE COMPRAS AÑADIR CAMPO PARA SELECCIONAR TIPO DE BASE IMPONIBLE
        [DataMember]
        public string TaxBaseType { get; set; }
        //[2022/07/19][RLAZARO2] - MEJORA #41: REGISTRO DE GASTOS-REGISTRO DE COMPRAS AÑADIR CAMPO PARA SELECCIONAR TIPO DE RENTA NO DOMICILIADO
        [DataMember]
        public string TaxTypeNonResident { get; set; }
        //[2022/07/19][RLAZARO2] - MEJORA #42: REGISTRO DE GASTOS-REGISTRO DE COMPRAS AÑADIR CAMPO PARA SELECCIONAR MOD.SERV.PRE. NO DOMICILIADO
        [DataMember]
        public string ModeServiceProvidedNonResident { get; set; }
    }


    [DataContract]
    public class Expense : Expense_Base
    {
        [DataMember]
        public BPartner BPartner { get; set; }
        [DataMember]
        public Category Category { get; set; }
        [DataMember]
        public Company Company { get; set; }
        [DataMember]
        public User User { get; set; }
        //[DataMember]
        //public ExpReport ExpReport { get; set; }
        //[DataMember]
        //public FundRefund FundRefund { get; set; }
        [DataMember]
        public Policy Policy { get; set; }
        [DataMember]
        public List<ExpTrace> ExpTrace { get; set; }
        //[DataMember]
        //public List<File> File { get; set; }
    }

}
