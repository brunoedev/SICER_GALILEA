using System;
using System.Collections.Generic;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains
{
    public class IncomingPayments : IncomingPayments_Base
    {
        public IncomingPayments(bool initialize)
        {
            if (initialize)
            {
                PaymentChecks = new List<PaymentChecks>();
                PaymentInvoices = new List<PaymentInvoices>();
                DocObjectCode = "bopot_IncomingPayments";
                DocRate = 0;
                BankChargeAmount = 0;
                TransferSum = 0;
                CashSum = 0;
                CashSumFC = 0;
            }
        }

        #region LOCALIZACIÓN
        public object U_MSSL_TMP { get; set; }
        public object U_MSSL_NCD { get; set; }
        public object U_MSSL_FCD { get; set; }
        public object U_MSSL_SCR { get; set; }
        public object U_MSSL_NCR { get; set; }
        public object U_MSSL_SNB { get; set; }
        public object U_MSSL_BAN { get; set; }
        public string U_MSSL_CPP { get; set; }
        #endregion

        #region SICER, CAMPOS ESTÁNDAR
        public string U_SCR_MGD { get; set; }
        public string U_SCR_MMI { get; set; }
        public string U_SCR_COS { get; set; }

        #endregion

        #region SICER, FONDOS DE TERCERO - CLIENTE ESTUDIO RODRIGO
        public string U_MSS_SERIE { get; set; }
        public string U_MSS_NROPF { get; set; }
        public object U_MSS_NROSF { get; set; }
        public object U_MSS_ABOR { get; set; }
        public string U_MSS_CDOS { get; set; }
        public object U_MSS_ACDC { get; set; }
        public object U_MSS_CDSN { get; set; }
        public object U_MSS_NMSN { get; set; }
        public object U_MSS_WRE_Migrado { get; set; }
        public object U_MSS_CDPL { get; set; }
        public object U_MSS_FCPL { get; set; }
        #endregion

    }

    public class IncomingPayments_Base
    {

        //public int?? DocNum { get; set; }
        public string DocType { get; set; }
        //public string HandWritten { get; set; }
        //public string Print?ed { get; set; }
        public DateTime? DocDate { get; set; }
        public DateTime? TaxDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string Address { get; set; }
        public string CashAccount { get; set; }
        public string DocCurrency { get; set; }
        public decimal? CashSum { get; set; }
        public string CheckAccount { get; set; }
        public string TransferAccount { get; set; }
        public decimal? TransferSum { get; set; }
        public DateTime? TransferDate { get; set; }
        public string TransferReference { get; set; }
        //public string LocalCurrency { get; set; }
        public decimal? DocRate { get; set; }
        public string Reference1 { get; set; }
        public object Reference2 { get; set; }
        public object CounterReference { get; set; }
        public object Remarks { get; set; }
        public string JournalRemarks { get; set; }
        //public string SplitTransaction { get; set; }
        public object ContactPersonCode { get; set; }
        //public string ApplyVAT { get; set; }
        //public int?? Series { get; set; }
        public object BankCode { get; set; }
        public object BankAccount { get; set; }
        public decimal? DiscountPercent { get; set; }
        public object ProjectCode { get; set; }
        //public string CurrencyIsLocal { get; set; }
        public decimal? DeductionPercent { get; set; }
        public decimal? DeductionSum { get; set; }
        public decimal? CashSumFC { get; set; }
        public decimal? CashSumSys { get; set; }
        public object BoeAccount { get; set; }
        public decimal? BillOfExchangeAmount { get; set; }
        public object BillofExchangeStatus { get; set; }
        public decimal? BillOfExchangeAmountFC { get; set; }
        public decimal? BillOfExchangeAmountSC { get; set; }
        public object BillOfExchangeAgent { get; set; }
        public object WTCode { get; set; }
        public decimal? WTAmount { get; set; }
        public decimal? WTAmountFC { get; set; }
        public decimal? WTAmountSC { get; set; }
        public object WTAccount { get; set; }
        public decimal? WTTaxableAmount { get; set; }
        public string Proforma { get; set; }
        public object PayToBankCode { get; set; }
        public object PayToBankBranch { get; set; }
        public object PayToBankAccountNo { get; set; }
        public string PayToCode { get; set; }
        public object PayToBankCountry { get; set; }
        public string IsPayToBank { get; set; }
        public int? DocEntry { get; set; }
        public string PaymentPriority { get; set; }
        public object TaxGroup { get; set; }
        public decimal? BankChargeAmount { get; set; }
        public decimal? BankChargeAmountInFC { get; set; }
        public decimal? BankChargeAmountInSC { get; set; }
        //public decimal? UnderOverpaymentdifference { get; set; }
        //public decimal? UnderOverpaymentdiffSC { get; set; }
        //public decimal? WtBaseSum { get; set; }
        //public decimal? WtBaseSumFC { get; set; }
        //public decimal? WtBaseSumSC { get; set; }
        public string VatDate { get; set; }
        public string TransactionCode { get; set; }
        public string PaymentType { get; set; }
        public decimal? TransferRealAmount { get; set; }
        public string DocObjectCode { get; set; }
        //public string DocTypte { get; set; }
        //public object LocationCode { get; set; }
        public string Cancelled { get; set; }
        public string ControlAccount { get; set; }
        //public decimal? UnderOverpaymentdiffFC { get; set; }
        //public string AuthorizationStatus { get; set; }
        //public object BPLID { get; set; }
        //public object BPLName { get; set; }
        //public object VATRegNum { get; set; }
        //public object BlanketAgreement { get; set; }
        //public string PaymentByWTCertif { get; set; }
        //public object Cig { get; set; }
        //public object Cup { get; set; }
        public List<PaymentChecks> PaymentChecks { get; set; }
        public List<PaymentInvoices> PaymentInvoices { get; set; }
        //public object[] PaymentCreditCards { get; set; }
        //public object[] PaymentAccounts { get; set; }
        //public Billofexchange BillOfExchange { get; set; }
        //public object[] WithholdingTaxCertificatesCollection { get; set; }
        //public object[] ElectronicProtocols { get; set; }
        public List<CashFlowAssignments> CashFlowAssignments { get; set; }
        //public object[] Payments_ApprovalRequests { get; set; }
        //public object[] WithholdingTaxDataWTXCollection { get; set; }
    }

    public class PaymentInvoices
    {
        public int? LineNum { get; set; }
        public int? DocEntry { get; set; }
        public decimal? SumApplied { get; set; }
        public decimal? AppliedFC { get; set; }
        public decimal? AppliedSys { get; set; }
        public decimal? DocRate { get; set; }
        public int? DocLine { get; set; }
        public string InvoiceType { get; set; }
        public decimal? DiscountPercent { get; set; }
        public decimal? PaidSum { get; set; }
        public int? InstallmentId { get; set; }
        //public decimal? WitholdingTaxApplied { get; set; }
        //public decimal? WitholdingTaxAppliedFC { get; set; }
        //public decimal? WitholdingTaxAppliedSC { get; set; }
        //public object LinkDate { get; set; }
        public object DistributionRule { get; set; }
        public object DistributionRule2 { get; set; }
        public object DistributionRule3 { get; set; }
        public object DistributionRule4 { get; set; }
        public object DistributionRule5 { get; set; }
        public decimal? TotalDiscount { get; set; }
        public decimal? TotalDiscountFC { get; set; }
        public decimal? TotalDiscountSC { get; set; }
        public object U_MSS_SCNUM { get; set; }
    }

    public class PaymentChecks
    {
        public PaymentChecks()
        {
            CountryCode = "PE";
        }
        public string CheckAccount { get; set; }
        public string CountryCode { get; set; }
        public string BankCode { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? CheckSum { get; set; }
        public int? CheckNumber { get; set; }
    }

}


