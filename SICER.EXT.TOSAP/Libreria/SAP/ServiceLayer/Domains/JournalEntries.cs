using System;
using System.Collections.Generic;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains
{
    /// <summary>
    /// Objeto JournalEntry para la base de datos de REM
    /// NOTA: Modificar para obtener una versión de la DLL acorde a la BD del cliente donde se instalará el SICER
    /// </summary>
    public class JournalEntries : JournalEntries_Base
    {
        public JournalEntries()
        {
            U_MSS_ORPT = "S";
        }
        public string U_SCR_MGD { get; set; }
        public string U_SCR_COS { get; set; }

        public object U_MSS_USUC { get; set; }
        public object U_MSS_REF1 { get; set; }
        public object U_MSS_REF2 { get; set; }
        public object U_MSS_REF3 { get; set; }
        public object U_MSS_REF4 { get; set; }
        public object U_MSS_WRE_Migrado { get; set; }
        public object U_MSS_CDSN { get; set; }
        public object U_MSS_NMSN { get; set; }
        public string U_MSS_ORPT { get; set; }
    }

    /// <summary>
    /// Objeto JournalEntry común entre cualquier base de datos SAP B1.
    /// </summary>
    public class JournalEntries_Base
    {
        public DateTime? ReferenceDate { get; set; }
        public string Memo { get; set; }
        public string Reference { get; set; }
        public string Reference2 { get; set; }
        public object TransactionCode { get; set; }
        public object ProjectCode { get; set; }
        public DateTime? TaxDate { get; set; }
        public int? JdtNum { get; set; }
        public object Indicator { get; set; }
        public string UseAutoStorno { get; set; }
        public object StornoDate { get; set; }
        public object VatDate { get; set; }
        public int? Series { get; set; }
        public string StampTax { get; set; }
        public DateTime? DueDate { get; set; }
        public string AutoVAT { get; set; }
        public int? Number { get; set; }
        public object FolioNumber { get; set; }
        public object FolioPrefixString { get; set; }
        public string ReportEU { get; set; }
        public string Report347 { get; set; }
        public string Printed { get; set; }
        public object LocationCode { get; set; }
        public string OriginalJournal { get; set; }
        public int? Original { get; set; }
        public string BaseReference { get; set; }
        public string BlockDunningLetter { get; set; }
        public string AutomaticWT { get; set; }
        public decimal? WTSum { get; set; }
        public decimal? WTSumSC { get; set; }
        public decimal? WTSumFC { get; set; }
        public object SignatureInputMessage { get; set; }
        public object SignatureDigest { get; set; }
        public object CertificationNumber { get; set; }
        public object PrivateKeyVersion { get; set; }
        public string Corisptivi { get; set; }
        public object Reference3 { get; set; }
        public object DocumentType { get; set; }
        public string DeferredTax { get; set; }
        public object BlanketAgreementNumber { get; set; }
        public object OperationCode { get; set; }
        public string ResidenceNumberType { get; set; }
        public string ECDPostingType { get; set; }
        public object ExposedTransNumber { get; set; }
        public object PointOfIssueCode { get; set; }
        public object Letter { get; set; }
        public object FolioNumberFrom { get; set; }
        public object FolioNumberTo { get; set; }
        public string IsCostCenterTransfer { get; set; }
        public object ReportingSectionControlStatementVAT { get; set; }
        public string ExcludeFromTaxReportControlStatementVAT { get; set; }
        public object SAPPassport { get; set; }
        public object Cig { get; set; }
        public object Cup { get; set; }
        public string AdjustTransaction { get; set; }

        public List<JournalEntryLines> JournalEntryLines { get; set; }
        public object[] WithholdingTaxDataCollection { get; set; }
    }

    public class JournalEntryLines : JournalEntryLines_Base
    {
        public object U_MSS_CDSN { get; set; }
        public object U_MSS_NMSN { get; set; }
        public object U_MSS_MODE { get; set; }
        public object U_MSS_REF1 { get; set; }
        public object U_MSS_REF2 { get; set; }
        public object U_MSS_REF3 { get; set; }
        public object U_MSS_REF4 { get; set; }
        public object U_MSS_ABDO { get; set; }
        public object U_MSS_TPFACT { get; set; }
        public object U_MSS_GSCL { get; set; }
        public object U_MSS_BADE { get; set; }
        public object U_MSS_CUDE { get; set; }
        public object U_MSS_CDOS { get; set; }
        public object U_MSS_TPGT { get; set; }
        public object U_MSS_NROPF { get; set; }
        public object U_MSS_NROSF { get; set; }
        public object U_MSS_ABOR { get; set; }
        public object U_MSS_NROS { get; set; }
        public object U_MSS_ESTREG { get; set; }
        public object U_MSSC_REAC { get; set; }
        public object U_MSSC_EIGT { get; set; }
        public object U_MSSC_MIGT { get; set; }
        public object U_MSS_PRFD { get; set; }
        public object U_MSS_COCE { get; set; }
        public object U_MSS_DESCR { get; set; }
    }

    public class JournalEntryLines_Base
    {
        public int? Line_ID { get; set; }
        public string AccountCode { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public decimal? FCDebit { get; set; }
        public decimal? FCCredit { get; set; }
        public object FCCurrency { get; set; }
        public DateTime? DueDate { get; set; }
        public string ShortName { get; set; }
        public string ContraAccount { get; set; }
        public string LineMemo { get; set; }
        public string ReferenceDate1 { get; set; }
        public object ReferenceDate2 { get; set; }
        public string Reference1 { get; set; }
        public string Reference2 { get; set; }
        public object ProjectCode { get; set; }
        public object CostingCode { get; set; }
        public DateTime? TaxDate { get; set; }
        public decimal? BaseSum { get; set; }
        public object TaxGroup { get; set; }
        //public decimal? DebitSys { get; set; }
        //public decimal? CreditSys { get; set; }
        public DateTime? VatDate { get; set; }
        public string VatLine { get; set; }
        public decimal? SystemBaseAmount { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? SystemVatAmount { get; set; }
        public decimal? GrossValue { get; set; }
        public string AdditionalReference { get; set; }
        public object CheckAbs { get; set; }
        public object CostingCode2 { get; set; }
        public object CostingCode3 { get; set; }
        public object CostingCode4 { get; set; }
        public object TaxCode { get; set; }
        public string TaxPostAccount { get; set; }
        public object CostingCode5 { get; set; }
        public object LocationCode { get; set; }
        public string ControlAccount { get; set; }
        public decimal? EqualizationTaxAmount { get; set; }
        public decimal? SystemEqualizationTaxAmount { get; set; }
        public decimal? TotalTax { get; set; }
        public decimal? SystemTotalTax { get; set; }
        public string WTLiable { get; set; }
        public string WTRow { get; set; }
        public string PaymentBlock { get; set; }
        public object BlockReason { get; set; }
        public object FederalTaxID { get; set; }
        public object BPLID { get; set; }
        public object BPLName { get; set; }
        public object VATRegNum { get; set; }
        public string PaymentOrdered { get; set; }
        public object ExposedTransNumber { get; set; }
        public int? DocumentArray { get; set; }
        public int? DocumentLine { get; set; }
        public object CostElementCode { get; set; }
        public object Cig { get; set; }
        public object Cup { get; set; }

        public Cashflowassignment[] CashFlowAssignments { get; set; }
    }

    public class Cashflowassignment
    {
        public int? CashFlowAssignmentsID { get; set; }
        public int? CashFlowLineItemID { get; set; }
        public decimal? Credit { get; set; }
        public object PaymentMeans { get; set; }
        public object CheckNumber { get; set; }
        public decimal? AmountLC { get; set; }
        public decimal? AmountFC { get; set; }
        public int? JDTLineId { get; set; }
    }


    namespace JournalEntriesList
    {
        public class JournalEntriesList
        {
            public string odatametadata { get; set; }
            public Value[] value { get; set; }
        }

        public class Value : JournalEntries
        {
            // Solo para controlar la lista. 
        }
    }
}
