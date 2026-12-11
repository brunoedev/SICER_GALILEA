using Newtonsoft.Json;
using System.Collections.Generic;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains
{
    public class BusinessPartners_Base
    {
        public BusinessPartners_Base()
        {
            PayTermsGrpCode = -1;
            SalesPersonCode = -1;
            CreditCardCode = -1;
            Priority = -1;
            PaymentBlockDescription = -1;
            WithholdingTaxDeductionGroup = -1;

            //"GroupCode": 101, "PriceListNum": 1,"LanguageCode": 25,"Series": 2
            PriceListNum = 1;
        }

        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string CardType { get; set; }
        [JsonIgnore]
        public int GroupCode { get; set; }
        public string Address { get; set; }
        public object ZipCode { get; set; }
        public object MailAddress { get; set; }
        public object MailZipCode { get; set; }
        public object Phone1 { get; set; }
        public object Phone2 { get; set; }
        public object Fax { get; set; }
        public object ContactPerson { get; set; }
        public object Notes { get; set; }
        public int PayTermsGrpCode { get; set; }
        public float CreditLimit { get; set; }
        public float MaxCommitment { get; set; }
        public float DiscountPercent { get; set; }
        public string VatLiable { get; set; }
        public string FederalTaxID { get; set; }
        public string DeductibleAtSource { get; set; }
        public float DeductionPercent { get; set; }
        public object DeductionValidUntil { get; set; }
        //[JsonIgnore]
        public int PriceListNum { get; set; }
        public float IntrestRatePercent { get; set; }
        public float CommissionPercent { get; set; }
        public int CommissionGroupCode { get; set; }
        public object FreeText { get; set; }
        public int SalesPersonCode { get; set; }
        public string Currency { get; set; }
        public object RateDiffAccount { get; set; }
        public object Cellular { get; set; }
        public object AvarageLate { get; set; }
        public string City { get; set; }
        public string County { get; set; }
        public string Country { get; set; }
        public object MailCity { get; set; }
        public object MailCounty { get; set; }
        public string MailCountry { get; set; }
        public string EmailAddress { get; set; }
        public object Picture { get; set; }
        public object DefaultAccount { get; set; }
        public object DefaultBranch { get; set; }
        public string DefaultBankCode { get; set; }
        public string AdditionalID { get; set; }
        public object Pager { get; set; }
        public object FatherCard { get; set; }
        public object CardForeignName { get; set; }
        public string FatherType { get; set; }
        public object DeductionOffice { get; set; }
        public object ExportCode { get; set; }
        public float MinIntrest { get; set; }
        public float CurrentAccountBalance { get; set; }
        public float OpenDeliveryNotesBalance { get; set; }
        public float OpenOrdersBalance { get; set; }
        public object VatGroup { get; set; }
        public object ShippingType { get; set; }
        public object Password { get; set; }
        public object Indicator { get; set; }
        public object IBAN { get; set; }
        public int CreditCardCode { get; set; }
        public object CreditCardNum { get; set; }
        public object CreditCardExpiration { get; set; }
        public string DebitorAccount { get; set; }
        public object OpenOpportunities { get; set; }
        public string Valid { get; set; }
        public object ValidFrom { get; set; }
        public object ValidTo { get; set; }
        public object ValidRemarks { get; set; }
        public string Frozen { get; set; }
        public object FrozenFrom { get; set; }
        public object FrozenTo { get; set; }
        public object FrozenRemarks { get; set; }
        public object Block { get; set; }
        public string BillToState { get; set; }
        public object ExemptNum { get; set; }
        public int Priority { get; set; }
        public object FormCode1099 { get; set; }
        public object Box1099 { get; set; }
        public object PeymentMethodCode { get; set; }
        public string BackOrder { get; set; }
        public string PartialDelivery { get; set; }
        public string BlockDunning { get; set; }
        public object BankCountry { get; set; }
        public object HouseBank { get; set; }
        public object HouseBankCountry { get; set; }
        public object HouseBankAccount { get; set; }
        public object ShipToDefault { get; set; }
        public object DunningLevel { get; set; }
        public object DunningDate { get; set; }
        public string CollectionAuthorization { get; set; }
        public object DME { get; set; }
        public object InstructionKey { get; set; }
        public string SinglePayment { get; set; }
        public object ISRBillerID { get; set; }
        public string PaymentBlock { get; set; }
        public object ReferenceDetails { get; set; }
        public object HouseBankBranch { get; set; }
        public object OwnerIDNumber { get; set; }
        public int PaymentBlockDescription { get; set; }
        public object TaxExemptionLetterNum { get; set; }
        public float MaxAmountOfExemption { get; set; }
        public object ExemptionValidityDateFrom { get; set; }
        public object ExemptionValidityDateTo { get; set; }
        public object LinkedBusinessPartner { get; set; }
        public object LastMultiReconciliationNum { get; set; }
        public string DeferredTax { get; set; }
        public string Equalization { get; set; }
        public string SubjectToWithholdingTax { get; set; }
        public object CertificateNumber { get; set; }
        public object ExpirationDate { get; set; }
        public object NationalInsuranceNum { get; set; }
        public string AccrualCriteria { get; set; }
        public object WTCode { get; set; }
        public string BillToBuildingFloorRoom { get; set; }
        public string DownPaymentClearAct { get; set; }
        public object ChannelBP { get; set; }
        public object DefaultTechnician { get; set; }
        public string BilltoDefault { get; set; }
        public object CustomerBillofExchangDisc { get; set; }
        public object Territory { get; set; }
        public object ShipToBuildingFloorRoom { get; set; }
        public object CustomerBillofExchangPres { get; set; }
        public object ProjectCode { get; set; }
        public object VatGroupLatinAmerica { get; set; }
        public string DunningTerm { get; set; }
        public object Website { get; set; }
        public object OtherReceivablePayable { get; set; }
        public object BillofExchangeonCollection { get; set; }
        public string CompanyPrivate { get; set; }
        [JsonIgnore]
        public int LanguageCode { get; set; }
        public object UnpaidBillofExchange { get; set; }
        public int WithholdingTaxDeductionGroup { get; set; }
        public object ClosingDateProcedureNumber { get; set; }
        public object Profession { get; set; }
        public object BankChargesAllocationCode { get; set; }
        public string TaxRoundingRule { get; set; }
        public string Properties1 { get; set; }
        public string Properties2 { get; set; }
        public string Properties3 { get; set; }
        public string Properties4 { get; set; }
        public string Properties5 { get; set; }
        public string Properties6 { get; set; }
        public string Properties7 { get; set; }
        public string Properties8 { get; set; }
        public string Properties9 { get; set; }
        public string Properties10 { get; set; }
        public string Properties11 { get; set; }
        public string Properties12 { get; set; }
        public string Properties13 { get; set; }
        public string Properties14 { get; set; }
        public string Properties15 { get; set; }
        public string Properties16 { get; set; }
        public string Properties17 { get; set; }
        public string Properties18 { get; set; }
        public string Properties19 { get; set; }
        public string Properties20 { get; set; }
        public string Properties21 { get; set; }
        public string Properties22 { get; set; }
        public string Properties23 { get; set; }
        public string Properties24 { get; set; }
        public string Properties25 { get; set; }
        public string Properties26 { get; set; }
        public string Properties27 { get; set; }
        public string Properties28 { get; set; }
        public string Properties29 { get; set; }
        public string Properties30 { get; set; }
        public string Properties31 { get; set; }
        public string Properties32 { get; set; }
        public string Properties33 { get; set; }
        public string Properties34 { get; set; }
        public string Properties35 { get; set; }
        public string Properties36 { get; set; }
        public string Properties37 { get; set; }
        public string Properties38 { get; set; }
        public string Properties39 { get; set; }
        public string Properties40 { get; set; }
        public string Properties41 { get; set; }
        public string Properties42 { get; set; }
        public string Properties43 { get; set; }
        public string Properties44 { get; set; }
        public string Properties45 { get; set; }
        public string Properties46 { get; set; }
        public string Properties47 { get; set; }
        public string Properties48 { get; set; }
        public string Properties49 { get; set; }
        public string Properties50 { get; set; }
        public string Properties51 { get; set; }
        public string Properties52 { get; set; }
        public string Properties53 { get; set; }
        public string Properties54 { get; set; }
        public string Properties55 { get; set; }
        public string Properties56 { get; set; }
        public string Properties57 { get; set; }
        public string Properties58 { get; set; }
        public string Properties59 { get; set; }
        public string Properties60 { get; set; }
        public string Properties61 { get; set; }
        public string Properties62 { get; set; }
        public string Properties63 { get; set; }
        public string Properties64 { get; set; }
        public object CompanyRegistrationNumber { get; set; }
        public object VerificationNumber { get; set; }
        public string DiscountBaseObject { get; set; }
        public string DiscountRelations { get; set; }
        public string TypeReport { get; set; }
        public string ThresholdOverlook { get; set; }
        public string SurchargeOverlook { get; set; }
        public object DownPaymentInterimAccount { get; set; }
        public string OperationCode347 { get; set; }
        public string InsuranceOperation347 { get; set; }
        public string HierarchicalDeduction { get; set; }
        public string ShaamGroup { get; set; }
        public string WithholdingTaxCertified { get; set; }
        public string BookkeepingCertified { get; set; }
        public object PlanningGroup { get; set; }
        public string Affiliate { get; set; }
        public object Industry { get; set; }
        public object VatIDNum { get; set; }
        public object DatevAccount { get; set; }
        public string DatevFirstDataEntry { get; set; }
        public string UseShippedGoodsAccount { get; set; }
        public object GTSRegNo { get; set; }
        public object GTSBankAccountNo { get; set; }
        public object GTSBillingAddrTel { get; set; }
        public object ETaxWebSite { get; set; }
        public string HouseBankIBAN { get; set; }
        public object VATRegistrationNumber { get; set; }
        public object RepresentativeName { get; set; }
        public object IndustryType { get; set; }
        public object BusinessType { get; set; }
        [JsonIgnore]
        public int Series { get; set; }
        public object AutomaticPosting { get; set; }
        public object InterestAccount { get; set; }
        public object FeeAccount { get; set; }
        public object CampaignNumber { get; set; }
        public object AliasName { get; set; }
        public object DefaultBlanketAgreementNumber { get; set; }
        public string EffectiveDiscount { get; set; }
        public string NoDiscounts { get; set; }
        public string EffectivePrice { get; set; }
        public object GlobalLocationNumber { get; set; }
        public object EDISenderID { get; set; }
        public object EDIRecipientID { get; set; }
        public string ResidenNumber { get; set; }
        public object RelationshipCode { get; set; }
        public object RelationshipDateFrom { get; set; }
        public object RelationshipDateTill { get; set; }
        public object UnifiedFederalTaxID { get; set; }
        public object AttachmentEntry { get; set; }
        public object TypeOfOperation { get; set; }
        public string EndorsableChecksFromBP { get; set; }
        public string AcceptsEndorsedChecks { get; set; }
        public object OwnerCode { get; set; }
        public string BlockSendingMarketingContent { get; set; }
        public object AgentCode { get; set; }
        public object PriceMode { get; set; }
        public object EDocGenerationType { get; set; }
        public object EDocStreet { get; set; }
        public object EDocStreetNumber { get; set; }
        public object EDocBuildingNumber { get; set; }
        public object EDocZipCode { get; set; }
        public object EDocCity { get; set; }
        public object EDocCountry { get; set; }
        public object EDocDistrict { get; set; }
        public object EDocRepresentativeFirstName { get; set; }
        public object EDocRepresentativeSurname { get; set; }
        public object EDocRepresentativeCompany { get; set; }
        public object EDocRepresentativeFiscalCode { get; set; }
        public object EDocRepresentativeAdditionalId { get; set; }
        public object EDocPECAddress { get; set; }
        public object IPACodeForPA { get; set; }
        public object UpdateDate { get; set; }
        public object UpdateTime { get; set; }
        public string ExemptionMaxAmountValidationType { get; set; }
        public object ECommerceMerchantID { get; set; }
        public string UseBillToAddrToDetermineTax { get; set; }
        public string CreateDate { get; set; }
        public string CreateTime { get; set; }
        public object DefaultTransporterEntry { get; set; }
        public object DefaultTransporterLineNumber { get; set; }
        public string FCERelevant { get; set; }



        public List<BPAddresses> BPAddresses { get; set; }
        public object[] ContactEmployees { get; set; }
        public object[] BPAccountReceivablePaybleCollection { get; set; }
        public List<BPPaymenthMethod> BPPaymentMethods { get; set; }
        public List<BPWithholdingTaxCollection> BPWithholdingTaxCollection { get; set; }
        public object[] BPPaymentDates { get; set; }
        public object[] BPBranchAssignment { get; set; }
        public object[] BPBankAccounts { get; set; }
        public object[] BPFiscalTaxIDCollection { get; set; }
        public object[] DiscountGroups { get; set; }
        public BPIntrastatExtension BPIntrastatExtension { get; set; }
        public object[] BPBlockSendingMarketingContents { get; set; }
    }

    public class BusinessPartners : BusinessPartners_Base
    {
        #region Localización

        public string U_MSSL_BTP { get; set; }
        public string U_MSSL_BTD { get; set; }
        public string U_MSSL_BAP { get; set; }
        public string U_MSSL_BAM { get; set; }
        public string U_MSSL_BN1 { get; set; }
        public object U_MSSL_BN2 { get; set; }
        public string U_MSSL_BAR { get; set; }
        public string U_MSSL_BPH { get; set; }
        public string U_MSSL_BVI { get; set; }
        public string U_MSSL_BBC { get; set; }
        public string U_MSSL_BEP { get; set; }
        public string U_MSSL_BEC { get; set; }
        public string U_MSSL_BCC { get; set; }
        public string U_MSSL_BCD { get; set; }

        #endregion

        public string U_MSSL_BCV { get; set; }
        public object U_MSS_COD { get; set; }
        public object U_MSS_GEC1 { get; set; }
        public object U_MSS_USUM { get; set; }
        public object U_MSS_COAG { get; set; }
        public object U_MSS_DEAG { get; set; }
        public object U_MSS_FDAG { get; set; }
        public object U_MSS_FHAG { get; set; }
        public object U_MSS_UCAG { get; set; }
        public object U_MSS_UMAG { get; set; }
        public object U_MSS_REF1 { get; set; }
        public object U_MSS_REF2 { get; set; }
        public object U_MSS_REF3 { get; set; }
        public object U_MSS_GEC2 { get; set; }
        public object U_MSS_REF4 { get; set; }
        public object U_MSS_FINL { get; set; }
        public object U_MSS_FCEL { get; set; }
        public object U_MSS_MOCE { get; set; }
        public object U_MSS_TPLA { get; set; }
        public object U_MSS_FENA { get; set; }
        public object U_MSS_INIC { get; set; }
        public object U_MSS_PCC1 { get; set; }
        public object U_MSS_PCC2 { get; set; }
        public object U_MSS_REJU { get; set; }
        public object U_MSS_TINA { get; set; }
        public object U_MSS_ASFA { get; set; }
        public object U_MSS_PSMP { get; set; }
        public object U_MSS_ISMP { get; set; }
        public object U_MSS_FSMP { get; set; }
        public object U_MSS_PSFO { get; set; }
        public object U_MSS_ISFO { get; set; }
        public object U_MSS_FSFO { get; set; }
        public object U_MSS_PSRS { get; set; }
        public object U_MSS_ISRS { get; set; }
        public object U_MSS_FSRS { get; set; }
        public object U_MSS_ABOG { get; set; }
        public object U_MSS_PEPS { get; set; }
        public object U_MSS_IEPS { get; set; }
        public object U_MSS_FEPS { get; set; }
        public object U_MSS_PSTR { get; set; }
        public object U_MSS_ISTR { get; set; }
        public object U_MSS_FSTR { get; set; }
        public object U_MSS_REPE { get; set; }
        public object U_MSS_PSVL { get; set; }
        public object U_MSS_ISVL { get; set; }
        public object U_MSS_FSVL { get; set; }
        public object U_MSS_COBR { get; set; }
        public object U_MSS_MNPC { get; set; }
        public object U_MSS_GSCL { get; set; }
        public object U_MSS_TIPO { get; set; }
        public object U_MSS_AFAC { get; set; }
        public object U_MSS_PFI { get; set; }
        public object U_MSS_CGRE { get; set; }
        public object U_MSS_USUC { get; set; }
        public object U_MSS_WRE_Migrado { get; set; }
    }


    public class BPIntrastatExtension
    {
    }

    public class BPAddresses
    {
        public string AddressName { get; set; }
        public string Street { get; set; }
        public object Block { get; set; }
        public object ZipCode { get; set; }
        public string City { get; set; }
        public string County { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public object FederalTaxID { get; set; }
        public object TaxCode { get; set; }
        public object BuildingFloorRoom { get; set; }
        public string AddressType { get; set; }
        public object AddressName2 { get; set; }
        public object AddressName3 { get; set; }
        public object TypeOfAddress { get; set; }
        public object StreetNo { get; set; }
        public string BPCode { get; set; }
        public int RowNum { get; set; }
        public object GlobalLocationNumber { get; set; }
        public object Nationality { get; set; }
        public object TaxOffice { get; set; }
        public object GSTIN { get; set; }
        public object GstType { get; set; }
        public string CreateDate { get; set; }
        public string CreateTime { get; set; }
    }

    public class BPWithholdingTaxCollection
    {
        public string WTCode { get; set; }
        public string BPCode { get; set; }
    }

    public class BPPaymenthMethod
    {
        public string BPCode { get; set; }
        public string RowNumber { get; set; }
        public string PaymentMethodCode { get; set; }
    }
}

