using System;
using System.Collections.Generic;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains
{

    public class PurchaseInvoices : PurchaseInvoices_Base
    {
        // Others Users fields

        public string U_SCR_MGD { get; set; }
        public string U_SCR_TOS { get; set; }
        public string U_SCR_COS { get; set; }
        public string U_SCR_ADJ { get; set; }
        public string U_SCR_MMI { get; set; }


        public string U_MSS_NROSF { get; set; }
        public Nullable<System.DateTime> U_MSS_FCPF { get; set; }
        public string U_MSSL_TOP { get; set; }
        public object U_MSSL_TBI { get; set; }
        public object U_MSSL_TDC { get; set; }
        public object U_MSSL_CBS { get; set; }
        public object U_MSSL_TDO { get; set; }
        public object U_MSSL_SDO { get; set; }
        public object U_MSSL_CDO { get; set; }
        public object U_MSSL_FDO { get; set; }
        public object U_MSSL_ADU { get; set; }
        public object U_MSSL_CAD { get; set; }
        public object U_MSSL_TRH { get; set; }
        public object U_MSSL_PRH { get; set; }
        public object U_MSSL_TAN { get; set; }
        public object U_MSSL_ADT { get; set; }
        public object U_MSSL_AUD { get; set; }
        public object U_MSSL_CDT { get; set; }
        public Nullable<decimal> U_MSSL_PDT { get; set; }
        public Nullable<decimal> U_MSSL_MDT { get; set; }
        public object U_MSSL_ODT { get; set; }
        public object U_MSSL_TRT { get; set; }
        public object U_MSSL_MSP { get; set; }
        public object U_MSSL_DDT { get; set; }
        public object U_MSSL_FDT { get; set; }
        public object U_MSSL_MTR { get; set; }
        public object U_MSSL_RTR { get; set; }
        public object U_MSSL_NTR { get; set; }
        public object U_MSSL_DTR { get; set; }
        public object U_MSSL_NCD { get; set; }
        public object U_MSSL_LCD { get; set; }
        public object U_MSSL_MVH { get; set; }
        public object U_MSSL_PVH { get; set; }
        public object U_MSSL_TLV { get; set; }
        public object U_MSSL_DEX { get; set; }
        public string U_MSSL_EXP { get; set; }
        public string U_MSSL_RCI { get; set; }
        public object U_MSSL_RDT { get; set; }
        public object U_MSSL_PDE { get; set; }
        public object U_MSSL_FPC { get; set; }
        public object U_MSSL_FNC { get; set; }
        public string U_MSSL_PRT { get; set; }
        public string U_MSSL_BTD { get; set; }
        public object U_MSS_CSNF { get; set; }
        public object U_MSS_PRFI { get; set; }
        public object U_MSS_NUFI { get; set; }
        public object U_MSS_RSNF { get; set; }
        public object U_MSS_CODF { get; set; }
        public object U_MSS_CDOS { get; set; }
        public object U_MSS_AREA { get; set; }
        public object U_MSS_GCOB { get; set; }
        public object U_MSS_GSCL { get; set; }
        public object U_MSS_PRFD { get; set; }
        public object U_MSS_MNPF { get; set; }
        public object U_MSS_ORPT { get; set; }
        public object U_MSS_CDSN { get; set; }
        public object U_MSS_NMSN { get; set; }
        public object U_MSS_SLPU { get; set; }
        public object U_MSS_TORT { get; set; }
        public object U_MSS_APPU { get; set; }
        public object U_MSS_DSST { get; set; }
        public object U_MSS_ABOR { get; set; }
        public object U_MSS_AEMI { get; set; }
        public object U_MSS_ACOB { get; set; }
        public object U_MSS_MESD { get; set; }
        public object U_MSS_STOR { get; set; }
        public object U_MSS_RUTFE { get; set; }
        public object U_MSS_ESTREG { get; set; }
        public object U_MSS_TING { get; set; }
        public object U_MSS_REF1 { get; set; }
        public object U_MSS_REF2 { get; set; }
        public object U_MSS_REF3 { get; set; }
        public object U_MSS_REF4 { get; set; }
        public object U_MSS_RESP { get; set; }
        public object U_MSS_TPGT { get; set; }
        public object U_MSS_NREQ { get; set; }
        public object U_MSS_NROC { get; set; }
        public object U_MSS_WRE_Migrado { get; set; }
        public object U_MSS_NROPF { get; set; }
        public object U_MSSL_PTP { get; set; }
        public object U_MSSL_PST { get; set; }
        public string U_MSSC_REAC { get; set; }
        public string U_MSSC_EIGT { get; set; }
        public object U_MSSC_MIGT { get; set; }
    }

    public class PurchaseInvoices_Base
    {
        public PurchaseInvoices_Base()
        {
            DocObjectCode = "oPurchaseInvoices";
            IssuingReason = 7; // The valid values are: '1' - 'Sales Return',  '2' - 'Post sale discount',  '3' - 'Deficiency in service',  '4' - 'Correction in invoice',  '5' - 'Change in POS',  '6' - 'Finalization of Provisional Assessment',  '7' - 'Others'"
            RelatedType = -1; // The valid values are: '-1' - '',  '24' - 'Incoming Payment',  '46' - 'Outgoing Payments'"
            //DocRate = 1;
            TransportationCode = -1;
            PaymentGroupCode = -1;
            LanguageCode = 25;
            NumberOfInstallments = 1;
            DocumentLines = new List<DocumentLines>();
            DocumentInstallments = new List<DocumentInstallments>();

        }
        public Nullable<int> DocEntry { get; set; }
        public Nullable<int> DocNum { get; set; }
        public string DocType { get; set; }
        public string HandWritten { get; set; }
        public string Printed { get; set; }
        public Nullable<System.DateTime> DocDate { get; set; }
        public Nullable<System.DateTime> DocDueDate { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string Address { get; set; }
        public object NumAtCard { get; set; }
        public Nullable<decimal> DocTotal { get; set; }
        public object AttachmentEntry { get; set; }
        public string DocCurrency { get; set; }
        public Nullable<decimal> DocRate { get; set; }
        public string Reference1 { get; set; }
        public object Reference2 { get; set; }
        public object Comments { get; set; }
        public string JournalMemo { get; set; }
        public Nullable<int> PaymentGroupCode { get; set; }
        public string DocTime { get; set; }
        public Nullable<int> SalesPersonCode { get; set; }
        public Nullable<int> TransportationCode { get; set; }
        public string Confirmed { get; set; }
        public object ImportFileNum { get; set; }
        public string SummeryType { get; set; }
        public Nullable<int> ContactPersonCode { get; set; }
        public string ShowSCN { get; set; }
        public Nullable<int> Series { get; set; }
        public Nullable<System.DateTime> TaxDate { get; set; }
        public string PartialSupply { get; set; }
        public string DocObjectCode { get; set; }
        public object ShipToCode { get; set; }
        public string Indicator { get; set; }
        public string FederalTaxID { get; set; }
        public Nullable<decimal> DiscountPercent { get; set; }
        public object PaymentReference { get; set; }
        public string CreationDate { get; set; }
        public string UpdateDate { get; set; }
        public Nullable<int> FinancialPeriod { get; set; }
        public Nullable<int> TransNum { get; set; }
        public Nullable<decimal> VatSum { get; set; }
        public Nullable<decimal> VatSumSys { get; set; }
        public Nullable<decimal> VatSumFc { get; set; }
        public string NetProcedure { get; set; }
        public Nullable<decimal> DocTotalFc { get; set; }
        public Nullable<decimal> DocTotalSys { get; set; }
        public object Form1099 { get; set; }
        public object Box1099 { get; set; }
        public string RevisionPo { get; set; }
        public object RequriedDate { get; set; }
        public object CancelDate { get; set; }
        public string BlockDunning { get; set; }
        public string Submitted { get; set; }
        public Nullable<int> Segment { get; set; }
        public string PickStatus { get; set; }
        public string Pick { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentBlock { get; set; }
        public object PaymentBlockEntry { get; set; }
        public object CentralBankIndicator { get; set; }
        public string MaximumCashDiscount { get; set; }
        public string Reserve { get; set; }
        public object Project { get; set; }
        public object ExemptionValidityDateFrom { get; set; }
        public object ExemptionValidityDateTo { get; set; }
        public string WareHouseUpdateType { get; set; }
        public string Rounding { get; set; }
        public object ExternalCorrectedDocNum { get; set; }
        public object InternalCorrectedDocNum { get; set; }
        public object NextCorrectingDocument { get; set; }
        public string DeferredTax { get; set; }
        public object TaxExemptionLetterNum { get; set; }
        public Nullable<decimal> WTApplied { get; set; }
        public Nullable<decimal> WTAppliedFC { get; set; }
        public string BillOfExchangeReserved { get; set; }
        public object AgentCode { get; set; }
        public Nullable<decimal> WTAppliedSC { get; set; }
        public Nullable<decimal> TotalEqualizationTax { get; set; }
        public Nullable<decimal> TotalEqualizationTaxFC { get; set; }
        public Nullable<decimal> TotalEqualizationTaxSC { get; set; }
        public Nullable<int> NumberOfInstallments { get; set; }
        public string ApplyTaxOnFirstInstallment { get; set; }
        public Nullable<decimal> WTNonSubjectAmount { get; set; }
        public Nullable<decimal> WTNonSubjectAmountSC { get; set; }
        public Nullable<decimal> WTNonSubjectAmountFC { get; set; }
        public Nullable<decimal> WTExemptedAmount { get; set; }
        public Nullable<decimal> WTExemptedAmountSC { get; set; }
        public Nullable<decimal> WTExemptedAmountFC { get; set; }
        public Nullable<decimal> BaseAmount { get; set; }
        public Nullable<decimal> BaseAmountSC { get; set; }
        public Nullable<decimal> BaseAmountFC { get; set; }
        public Nullable<decimal> WTAmount { get; set; }
        public Nullable<decimal> WTAmountSC { get; set; }
        public Nullable<decimal> WTAmountFC { get; set; }
        public object VatDate { get; set; }
        public object DocumentsOwner { get; set; }
        public string FolioPrefixString { get; set; }
        public Nullable<int> FolioNumber { get; set; }
        public string DocumentSubType { get; set; }
        public object BPChannelCode { get; set; }
        public object BPChannelContact { get; set; }
        public string Address2 { get; set; }
        public string DocumentStatus { get; set; }
        public string PeriodIndicator { get; set; }
        public string PayToCode { get; set; }
        public object ManualNumber { get; set; }
        public string UseShpdGoodsAct { get; set; }
        public string IsPayToBank { get; set; }
        public object PayToBankCountry { get; set; }
        public object PayToBankCode { get; set; }
        public object PayToBankAccountNo { get; set; }
        public object PayToBankBranch { get; set; }
        public object BPL_IDAssignedToInvoice { get; set; }
        public Nullable<decimal> DownPayment { get; set; }
        public string ReserveInvoice { get; set; }
        public Nullable<int> LanguageCode { get; set; }
        public object TrackingNumber { get; set; }
        public object PickRemark { get; set; }
        public object ClosingDate { get; set; }
        public object SequenceCode { get; set; }
        public object SequenceSerial { get; set; }
        public object SeriesString { get; set; }
        public object SubSeriesString { get; set; }
        public string SequenceModel { get; set; }
        public string UseCorrectionVATGroup { get; set; }
        public Nullable<decimal> TotalDiscount { get; set; }
        public Nullable<decimal> DownPaymentAmount { get; set; }
        public Nullable<decimal> DownPaymentPercentage { get; set; }
        public string DownPaymentType { get; set; }
        public Nullable<decimal> DownPaymentAmountSC { get; set; }
        public Nullable<decimal> DownPaymentAmountFC { get; set; }
        public Nullable<decimal> VatPercent { get; set; }
        public Nullable<decimal> ServiceGrossProfitPercent { get; set; }
        public object OpeningRemarks { get; set; }
        public object ClosingRemarks { get; set; }
        public Nullable<decimal> RoundingDiffAmount { get; set; }
        public Nullable<decimal> RoundingDiffAmountFC { get; set; }
        public Nullable<decimal> RoundingDiffAmountSC { get; set; }
        public string Cancelled { get; set; }
        public object SignatureInputMessage { get; set; }
        public object SignatureDigest { get; set; }
        public object CertificationNumber { get; set; }
        public object PrivateKeyVersion { get; set; }
        public string ControlAccount { get; set; }
        public string InsuranceOperation347 { get; set; }
        public string ArchiveNonremovableSalesQuotation { get; set; }
        public object GTSChecker { get; set; }
        public object GTSPayee { get; set; }
        public Nullable<int> ExtraMonth { get; set; }
        public Nullable<int> ExtraDays { get; set; }
        public Nullable<int> CashDiscountDateOffset { get; set; }
        public string StartFrom { get; set; }
        public string NTSApproved { get; set; }
        public object ETaxWebSite { get; set; }
        public object ETaxNumber { get; set; }
        public object NTSApprovedNumber { get; set; }
        public string EDocGenerationType { get; set; }
        public object EDocSeries { get; set; }
        public object EDocNum { get; set; }
        public object EDocExportFormat { get; set; }
        public string EDocStatus { get; set; }
        public object EDocErrorCode { get; set; }
        public object EDocErrorMessage { get; set; }
        public string DownPaymentStatus { get; set; }
        public object GroupSeries { get; set; }
        public object GroupNumber { get; set; }
        public string GroupHandWritten { get; set; }
        public object ReopenOriginalDocument { get; set; }
        public object ReopenManuallyClosedOrCanceledDocument { get; set; }
        public string CreateOnlineQuotation { get; set; }
        public object POSEquipmentNumber { get; set; }
        public object POSManufacturerSerialNumber { get; set; }
        public object POSCashierNumber { get; set; }
        public string ApplyCurrentVATRatesForDownPaymentsToDraw { get; set; }
        public string ClosingOption { get; set; }
        public object SpecifiedClosingDate { get; set; }
        public string OpenForLandedCosts { get; set; }
        public string AuthorizationStatus { get; set; }
        public Nullable<decimal> TotalDiscountFC { get; set; }
        public Nullable<decimal> TotalDiscountSC { get; set; }
        public string RelevantToGTS { get; set; }
        public object BPLName { get; set; }
        public object VATRegNum { get; set; }
        public object AnnualInvoiceDeclarationReference { get; set; }
        public object Supplier { get; set; }
        public object Releaser { get; set; }
        public object Receiver { get; set; }
        public object BlanketAgreementNumber { get; set; }
        public string IsAlteration { get; set; }
        public string CancelStatus { get; set; }
        public string AssetValueDate { get; set; }
        public string DocumentDelivery { get; set; }
        public object AuthorizationCode { get; set; }
        public object StartDeliveryDate { get; set; }
        public object StartDeliveryTime { get; set; }
        public object EndDeliveryDate { get; set; }
        public object EndDeliveryTime { get; set; }
        public object VehiclePlate { get; set; }
        public object ATDocumentType { get; set; }
        public object ElecCommStatus { get; set; }
        public object ElecCommMessage { get; set; }
        public string ReuseDocumentNum { get; set; }
        public string ReuseNotaFiscalNum { get; set; }
        public string PrintSEPADirect { get; set; }
        public object FiscalDocNum { get; set; }
        public object POSDailySummaryNo { get; set; }
        public object POSReceiptNo { get; set; }
        public object PointOfIssueCode { get; set; }
        public object Letter { get; set; }
        public object FolioNumberFrom { get; set; }
        public object FolioNumberTo { get; set; }
        public string InterimType { get; set; }
        public Nullable<int> RelatedType { get; set; }
        public object RelatedEntry { get; set; }
        public object SAPPassport { get; set; }
        public object DocumentTaxID { get; set; }
        public object DateOfReportingControlStatementVAT { get; set; }
        public object ReportingSectionControlStatementVAT { get; set; }
        public string ExcludeFromTaxReportControlStatementVAT { get; set; }
        public object POS_CashRegister { get; set; }
        public string UpdateTime { get; set; }
        public object PriceMode { get; set; }
        public string Revision { get; set; }
        public object OriginalRefNo { get; set; }
        public object OriginalRefDate { get; set; }
        public object GSTTransactionType { get; set; }
        public object OriginalCreditOrDebitNo { get; set; }
        public object OriginalCreditOrDebitDate { get; set; }
        public object TaxInvoiceNo { get; set; }
        public object TaxInvoiceDate { get; set; }
        public object ShipFrom { get; set; }
        public string CommissionTrade { get; set; }
        public string CommissionTradeReturn { get; set; }
        public string UseBillToAddrToDetermineTax { get; set; }
        public Nullable<int> IssuingReason { get; set; }
        public object SOIWizardId { get; set; }
        public object Cig { get; set; }
        public object Cup { get; set; }

        public object[] Document_ApprovalRequests { get; set; }
        public List<DocumentLines> DocumentLines { get; set; }
        public Ewaybilldetails EWayBillDetails { get; set; }
        public object[] ElectronicProtocols { get; set; }
        public object[] DocumentAdditionalExpenses { get; set; }
        public object[] WithholdingTaxDataWTXCollection { get; set; }
        public object[] WithholdingTaxDataCollection { get; set; }
        public object[] DocumentSpecialLines { get; set; }
        public List<DocumentInstallments> DocumentInstallments { get; set; }
        public object[] DownPaymentsToDraw { get; set; }
        public Taxextension TaxExtension { get; set; }
        public Addressextension AddressExtension { get; set; }
    }

    public class Ewaybilldetails
    {
    }

    public class Taxextension
    {
        public object TaxId0 { get; set; }
        public object TaxId1 { get; set; }
        public object TaxId2 { get; set; }
        public object TaxId3 { get; set; }
        public object TaxId4 { get; set; }
        public object TaxId5 { get; set; }
        public object TaxId6 { get; set; }
        public object TaxId7 { get; set; }
        public object TaxId8 { get; set; }
        public object TaxId9 { get; set; }
        public object State { get; set; }
        public object County { get; set; }
        public object Incoterms { get; set; }
        public object Vehicle { get; set; }
        public object VehicleState { get; set; }
        public object NFRef { get; set; }
        public object Carrier { get; set; }
        public object PackQuantity { get; set; }
        public object PackDescription { get; set; }
        public object Brand { get; set; }
        public object ShipUnitNo { get; set; }
        public Nullable<decimal> NetWeight { get; set; }
        public Nullable<decimal> GrossWeight { get; set; }
        public object StreetS { get; set; }
        public object BlockS { get; set; }
        public object BuildingS { get; set; }
        public object CityS { get; set; }
        public object ZipCodeS { get; set; }
        public object CountyS { get; set; }
        public object StateS { get; set; }
        public string CountryS { get; set; }
        public string StreetB { get; set; }
        public object BlockB { get; set; }
        public object BuildingB { get; set; }
        public string CityB { get; set; }
        public object ZipCodeB { get; set; }
        public string CountyB { get; set; }
        public string StateB { get; set; }
        public string CountryB { get; set; }
        public object ImportOrExport { get; set; }
        public object MainUsage { get; set; }
        public object GlobalLocationNumberS { get; set; }
        public object GlobalLocationNumberB { get; set; }
        public object TaxId12 { get; set; }
        public object TaxId13 { get; set; }
        public object BillOfEntryNo { get; set; }
        public object BillOfEntryDate { get; set; }
        public object OriginalBillOfEntryNo { get; set; }
        public object OriginalBillOfEntryDate { get; set; }
        public string ImportOrExportType { get; set; }
        public object PortCode { get; set; }
        public Nullable<int> DocEntry { get; set; }
    }

    public class Addressextension
    {
        public object ShipToStreet { get; set; }
        public object ShipToStreetNo { get; set; }
        public object ShipToBlock { get; set; }
        public object ShipToBuilding { get; set; }
        public object ShipToCity { get; set; }
        public object ShipToZipCode { get; set; }
        public object ShipToCounty { get; set; }
        public object ShipToState { get; set; }
        public string ShipToCountry { get; set; }
        public object ShipToAddressType { get; set; }
        public string BillToStreet { get; set; }
        public object BillToStreetNo { get; set; }
        public object BillToBlock { get; set; }
        public object BillToBuilding { get; set; }
        public string BillToCity { get; set; }
        public object BillToZipCode { get; set; }
        public string BillToCounty { get; set; }
        public string BillToState { get; set; }
        public string BillToCountry { get; set; }
        public object BillToAddressType { get; set; }
        public object ShipToGlobalLocationNumber { get; set; }
        public object BillToGlobalLocationNumber { get; set; }
        public object ShipToAddress2 { get; set; }
        public object ShipToAddress3 { get; set; }
        public object BillToAddress2 { get; set; }
        public object BillToAddress3 { get; set; }
        public object PlaceOfSupply { get; set; }
        public object PurchasePlaceOfSupply { get; set; }
        public Nullable<int> DocEntry { get; set; }
    }

    public class Linetaxjurisdiction
    {
        public string JurisdictionCode { get; set; }
        public Nullable<int> JurisdictionType { get; set; }
        public Nullable<decimal> TaxAmount { get; set; }
        public Nullable<decimal> TaxAmountSC { get; set; }
        public Nullable<decimal> TaxAmountFC { get; set; }
        public Nullable<decimal> TaxRate { get; set; }
        public Nullable<int> DocEntry { get; set; }
        public Nullable<int> LineNumber { get; set; }
        public Nullable<int> RowSequence { get; set; }
    }

    public class DocumentInstallments
    {
        public DocumentInstallments()
        {
            Percentage = 100;
            //DunningLevel = 0;
            PaymentOrdered = "tNO";
        }
        public Nullable<System.DateTime> DueDate { get; set; }
        public Nullable<decimal> Percentage { get; set; }
        public Nullable<decimal> Total { get; set; }
        public object LastDunningDate { get; set; }
        public Nullable<int> DunningLevel { get; set; }
        public object TotalFC { get; set; }
        public Nullable<int> InstallmentId { get; set; }
        public string PaymentOrdered { get; set; }
    }


    namespace PurchaseInvoicesList
    {
        public class PurchaseInvoicesList
        {
            public string odatametadata { get; set; }
            public Value[] value { get; set; }
        }

        public class Value : PurchaseInvoices
        {
            // Solo para controlar la lista. 
        }
    }
}
