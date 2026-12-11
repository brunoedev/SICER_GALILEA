using System;

namespace SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains
{
    public class DocumentLines : DocumentLines_Base
    {
        public object U_MSSL_CGP { get; set; }
        public object U_MSSL_CGD { get; set; }
        public Nullable<decimal> U_MSSL_INR { get; set; }
        public object U_MSS_EMUN { get; set; }
        public object U_MSS_LINT { get; set; }
        public object U_MSS_FINT { get; set; }
        public object U_MSS_ETDO { get; set; }
        public object U_MSS_NREQ { get; set; }
        public string U_MSS_ESTDO { get; set; }
        public object U_MSS_SLPU { get; set; }
        public object U_MSS_USRC { get; set; }
        public object U_MSS_FCRC { get; set; }
        public object U_MSS_HCRC { get; set; }
        public Nullable<decimal> U_MSS_CAIN { get; set; }
        public object U_MSS_SOLI { get; set; }
        public object U_MSS_LINE { get; set; }
        public Nullable<decimal> U_MSS_CDES { get; set; }
        public string U_MSS_ESTA { get; set; }
        public object U_MSS_FENT { get; set; }
        public object U_MSS_HENT { get; set; }
        public object U_MSS_NMEN { get; set; }
        public object U_MSS_NSOL { get; set; }
        public object U_MSS_UREC { get; set; }
    }

    public class DocumentLines_Base
    {
        public DocumentLines_Base()
        {
            SalesPersonCode = -1;
            ShippingMethod = -1;
            BaseType = -1;
        }
        public Nullable<int> LineNum { get; set; }
        public object ItemCode { get; set; }
        public object ItemDescription { get; set; }
        public Nullable<decimal> Quantity { get; set; }
        public object ShipDate { get; set; }
        public Nullable<decimal> Price { get; set; }
        public Nullable<decimal> PriceAfterVAT { get; set; }
        public string Currency { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public Nullable<decimal> DiscountPercent { get; set; }
        public object VendorNum { get; set; }
        public object SerialNum { get; set; }
        public object WarehouseCode { get; set; }
        public Nullable<int> SalesPersonCode { get; set; }
        public Nullable<decimal> CommisionPercent { get; set; }
        public string TreeType { get; set; }
        public string AccountCode { get; set; }
        public string UseBaseUnits { get; set; }
        public object SupplierCatNum { get; set; }
        public object CostingCode { get; set; }
        public string ProjectCode { get; set; }
        public object BarCode { get; set; }
        public string VatGroup { get; set; }
        public Nullable<decimal> Height1 { get; set; }
        public object Hight1Unit { get; set; }
        public Nullable<decimal> Height2 { get; set; }
        public object Height2Unit { get; set; }
        public Nullable<decimal> Lengh1 { get; set; }
        public object Lengh1Unit { get; set; }
        public Nullable<decimal> Lengh2 { get; set; }
        public object Lengh2Unit { get; set; }
        public Nullable<decimal> Weight1 { get; set; }
        public object Weight1Unit { get; set; }
        public Nullable<decimal> Weight2 { get; set; }
        public object Weight2Unit { get; set; }
        public Nullable<decimal> Factor1 { get; set; }
        public Nullable<decimal> Factor2 { get; set; }
        public Nullable<decimal> Factor3 { get; set; }
        public Nullable<decimal> Factor4 { get; set; }
        public Nullable<int> BaseType { get; set; }
        public object BaseEntry { get; set; }
        public object BaseLine { get; set; }
        public Nullable<decimal> Volume { get; set; }
        public object VolumeUnit { get; set; }
        public Nullable<decimal> Width1 { get; set; }
        public object Width1Unit { get; set; }
        public Nullable<decimal> Width2 { get; set; }
        public object Width2Unit { get; set; }
        public string Address { get; set; }
        public string TaxCode { get; set; }
        public string TaxType { get; set; }
        public string TaxLiable { get; set; }
        public string PickStatus { get; set; }
        public Nullable<decimal> PickQuantity { get; set; }
        public object PickListIdNumber { get; set; }
        public object OriginalItem { get; set; }
        public object BackOrder { get; set; }
        public object FreeText { get; set; }
        public Nullable<int> ShippingMethod { get; set; }
        public object POTargetNum { get; set; }
        public object POTargetEntry { get; set; }
        public object POTargetRowNum { get; set; }
        public string CorrectionInvoiceItem { get; set; }
        public Nullable<decimal> CorrInvAmountToStock { get; set; }
        public Nullable<decimal> CorrInvAmountToDiffAcct { get; set; }
        public Nullable<decimal> AppliedTax { get; set; }
        public Nullable<decimal> AppliedTaxFC { get; set; }
        public Nullable<decimal> AppliedTaxSC { get; set; }
        public string WTLiable { get; set; }
        public string DeferredTax { get; set; }
        public Nullable<decimal> EqualizationTaxPercent { get; set; }
        public Nullable<decimal> TotalEqualizationTax { get; set; }
        public Nullable<decimal> TotalEqualizationTaxFC { get; set; }
        public Nullable<decimal> TotalEqualizationTaxSC { get; set; }
        public Nullable<decimal> NetTaxAmount { get; set; }
        public Nullable<decimal> NetTaxAmountFC { get; set; }
        public Nullable<decimal> NetTaxAmountSC { get; set; }
        public object MeasureUnit { get; set; }
        public Nullable<decimal> UnitsOfMeasurment { get; set; }
        public Nullable<decimal> LineTotal { get; set; }
        public Nullable<decimal> TaxPercentagePerRow { get; set; }
        public Nullable<decimal> TaxTotal { get; set; }
        public object ConsumerSalesForecast { get; set; }
        public Nullable<decimal> ExciseAmount { get; set; }
        public Nullable<decimal> TaxPerUnit { get; set; }
        public Nullable<decimal> TotalInclTax { get; set; }
        public object CountryOrg { get; set; }
        public object SWW { get; set; }
        public object TransactionType { get; set; }
        public string DistributeExpense { get; set; }
        public Nullable<decimal> RowTotalFC { get; set; }
        public Nullable<decimal> RowTotalSC { get; set; }
        public Nullable<decimal> LastBuyInmPrice { get; set; }
        public Nullable<decimal> LastBuyDistributeSumFc { get; set; }
        public Nullable<decimal> LastBuyDistributeSumSc { get; set; }
        public Nullable<decimal> LastBuyDistributeSum { get; set; }
        public Nullable<decimal> StockDistributesumForeign { get; set; }
        public Nullable<decimal> StockDistributesumSystem { get; set; }
        public Nullable<decimal> StockDistributesum { get; set; }
        public Nullable<decimal> StockInmPrice { get; set; }
        public string PickStatusEx { get; set; }
        public Nullable<decimal> TaxBeforeDPM { get; set; }
        public Nullable<decimal> TaxBeforeDPMFC { get; set; }
        public Nullable<decimal> TaxBeforeDPMSC { get; set; }
        public object CFOPCode { get; set; }
        public object CSTCode { get; set; }
        public object Usage { get; set; }
        public string TaxOnly { get; set; }
        public Nullable<int> VisualOrder { get; set; }
        public Nullable<decimal> BaseOpenQuantity { get; set; }
        public Nullable<decimal> UnitPrice { get; set; }
        public string LineStatus { get; set; }
        public Nullable<decimal> PackageQuantity { get; set; }
        public object Text { get; set; }
        public string LineType { get; set; }
        public object COGSCostingCode { get; set; }
        public object COGSAccountCode { get; set; }
        public object ChangeAssemlyBoMWarehouse { get; set; }
        public Nullable<decimal> GrossBuyPrice { get; set; }
        public object GrossBase { get; set; }
        public Nullable<decimal> GrossProfitTotalBasePrice { get; set; }
        public object CostingCode2 { get; set; }
        public object CostingCode3 { get; set; }
        public object CostingCode4 { get; set; }
        public object CostingCode5 { get; set; }
        public object ItemDetails { get; set; }
        public object LocationCode { get; set; }
        public string ActualDeliveryDate { get; set; }
        public Nullable<decimal> RemainingOpenQuantity { get; set; }
        public Nullable<decimal> OpenAmount { get; set; }
        public Nullable<decimal> OpenAmountFC { get; set; }
        public Nullable<decimal> OpenAmountSC { get; set; }
        public object ExLineNo { get; set; }
        public object RequiredDate { get; set; }
        public Nullable<decimal> RequiredQuantity { get; set; }
        public object COGSCostingCode2 { get; set; }
        public object COGSCostingCode3 { get; set; }
        public object COGSCostingCode4 { get; set; }
        public object COGSCostingCode5 { get; set; }
        public object CSTforIPI { get; set; }
        public object CSTforPIS { get; set; }
        public object CSTforCOFINS { get; set; }
        public object CreditOriginCode { get; set; }
        public string WithoutInventoryMovement { get; set; }
        public object AgreementNo { get; set; }
        public object AgreementRowNumber { get; set; }
        public object ActualBaseEntry { get; set; }
        public object ActualBaseLine { get; set; }
        public Nullable<int> DocEntry { get; set; }
        public Nullable<decimal> Surpluses { get; set; }
        public Nullable<decimal> DefectAndBreakup { get; set; }
        public Nullable<decimal> Shortages { get; set; }
        public string ConsiderQuantity { get; set; }
        public string PartialRetirement { get; set; }
        public Nullable<decimal> RetirementQuantity { get; set; }
        public Nullable<decimal> RetirementAPC { get; set; }
        public string ThirdParty { get; set; }
        public object ExpenseType { get; set; }
        public object ReceiptNumber { get; set; }
        public object ExpenseOperationType { get; set; }
        public object FederalTaxID { get; set; }
        public object StgSeqNum { get; set; }
        public object StgEntry { get; set; }
        public object StgDesc { get; set; }
        public Nullable<int> UoMEntry { get; set; }
        public object UoMCode { get; set; }
        public Nullable<decimal> InventoryQuantity { get; set; }
        public Nullable<decimal> RemainingOpenInventoryQuantity { get; set; }
        public object ParentLineNum { get; set; }
        public Nullable<int> Incoterms { get; set; }
        public Nullable<int> TransportMode { get; set; }
        public string ItemType { get; set; }
        public string ChangeInventoryQuantityIndependently { get; set; }
        public string FreeOfChargeBP { get; set; }
        public object SACEntry { get; set; }
        public object HSNEntry { get; set; }
        public Nullable<decimal> GrossPrice { get; set; }
        public Nullable<decimal> GrossTotal { get; set; }
        public Nullable<decimal> GrossTotalFC { get; set; }
        public Nullable<decimal> GrossTotalSC { get; set; }
        public Nullable<int> NCMCode { get; set; }
        public object ShipFromCode { get; set; }
        public object ShipFromDescription { get; set; }

        public Linetaxjurisdiction[] LineTaxJurisdictions { get; set; }
        public object[] ImportProcesses { get; set; }
        public object[] GeneratedAssets { get; set; }
        public object[] DocumentLineAdditionalExpenses { get; set; }
        public object[] WithholdingTaxLines { get; set; }
        public object[] SerialNumbers { get; set; }
        public object[] BatchNumbers { get; set; }
        public object[] CCDNumbers { get; set; }
        public object[] DocumentLinesBinAllocations { get; set; }
    }


    /*
     "DocumentLines": [
             {
                "LineNum": 0,
                "ItemCode": null,
                "ItemDescription": null,
                "Quantity": 0.0,
                "ShipDate": null,
                "Price": 32483.0,
                "PriceAfterVAT": 32483.0,
                "Currency": "S/",
                "Rate": 0.0,
                "DiscountPercent": -8020.750,
                "VendorNum": null,
                "SerialNum": null,
                "WarehouseCode": null,
                "SalesPersonCode": -1,
                "CommisionPercent": 0.0,
                "TreeType": "iNotATree",
                "AccountCode": "10211011",
                "UseBaseUnits": "tNO",
                "SupplierCatNum": null,
                "CostingCode": null,
                "ProjectCode": "",
                "BarCode": null,
                "VatGroup": "",
                "Height1": 0.0,
                "Hight1Unit": null,
                "Height2": 0.0,
                "Height2Unit": null,
                "Lengh1": 0.0,
                "Lengh1Unit": null,
                "Lengh2": 0.0,
                "Lengh2Unit": null,
                "Weight1": 0.0,
                "Weight1Unit": null,
                "Weight2": 0.0,
                "Weight2Unit": null,
                "Factor1": 0.0,
                "Factor2": 0.0,
                "Factor3": 0.0,
                "Factor4": 0.0,
                "BaseType": -1,
                "BaseEntry": null,
                "BaseLine": null,
                "Volume": 0.0,
                "VolumeUnit": null,
                "Width1": 0.0,
                "Width1Unit": null,
                "Width2": 0.0,
                "Width2Unit": null,
                "Address": "PERU",
                "TaxCode": "IGV_EXE",
                "TaxType": "tt_Yes",
                "TaxLiable": "tYES",
                "PickStatus": "tNO",
                "PickQuantity": 0.0,
                "PickListIdNumber": null,
                "OriginalItem": null,
                "BackOrder": null,
                "FreeText": null,
                "ShippingMethod": -1,
                "POTargetNum": null,
                "POTargetEntry": null,
                "POTargetRowNum": null,
                "CorrectionInvoiceItem": "ciis_ShouldBe",
                "CorrInvAmountToStock": 0.0,
                "CorrInvAmountToDiffAcct": 0.0,
                "AppliedTax": 0.0,
                "AppliedTaxFC": 0.0,
                "AppliedTaxSC": 0.0,
                "WTLiable": "tYES",
                "DeferredTax": "tNO",
                "EqualizationTaxPercent": 0.0,
                "TotalEqualizationTax": 0.0,
                "TotalEqualizationTaxFC": 0.0,
                "TotalEqualizationTaxSC": 0.0,
                "NetTaxAmount": 0.0,
                "NetTaxAmountFC": 0.0,
                "NetTaxAmountSC": 0.0,
                "MeasureUnit": null,
                "UnitsOfMeasurment": 0.0,
                "LineTotal": 32483.0,
                "TaxPercentagePerRow": 0.0,
                "TaxTotal": 0.0,
                "ConsumerSalesForecast": null,
                "ExciseAmount": 0.0,
                "TaxPerUnit": 0.0,
                "TotalInclTax": 0.0,
                "CountryOrg": null,
                "SWW": null,
                "TransactionType": null,
                "DistributeExpense": "tYES",
                "RowTotalFC": 0.0,
                "RowTotalSC": 10827.670,
                "LastBuyInmPrice": 0.0,
                "LastBuyDistributeSumFc": 0.0,
                "LastBuyDistributeSumSc": 0.0,
                "LastBuyDistributeSum": 0.0,
                "StockDistributesumForeign": 0.0,
                "StockDistributesumSystem": 0.0,
                "StockDistributesum": 0.0,
                "StockInmPrice": 0.0,
                "PickStatusEx": "dlps_NotPicked",
                "TaxBeforeDPM": 0.0,
                "TaxBeforeDPMFC": 0.0,
                "TaxBeforeDPMSC": 0.0,
                "CFOPCode": null,
                "CSTCode": null,
                "Usage": null,
                "TaxOnly": "tNO",
                "VisualOrder": 0,
                "BaseOpenQuantity": 0.0,
                "UnitPrice": 400.0,
                "LineStatus": "bost_Open",
                "PackageQuantity": 0.0,
                "Text": null,
                "LineType": "dlt_Regular",
                "COGSCostingCode": null,
                "COGSAccountCode": null,
                "ChangeAssemlyBoMWarehouse": null,
                "GrossBuyPrice": 0.0,
                "GrossBase": -11,
                "GrossProfitTotalBasePrice": 32483.0,
                "CostingCode2": null,
                "CostingCode3": null,
                "CostingCode4": null,
                "CostingCode5": null,
                "ItemDetails": null,
                "LocationCode": null,
                "ActualDeliveryDate": "2019-12-06",
                "RemainingOpenQuantity": 0.0,
                "OpenAmount": 32483.0,
                "OpenAmountFC": 0.0,
                "OpenAmountSC": 10827.670,
                "ExLineNo": null,
                "RequiredDate": null,
                "RequiredQuantity": 0.0,
                "COGSCostingCode2": null,
                "COGSCostingCode3": null,
                "COGSCostingCode4": null,
                "COGSCostingCode5": null,
                "CSTforIPI": null,
                "CSTforPIS": null,
                "CSTforCOFINS": null,
                "CreditOriginCode": null,
                "WithoutInventoryMovement": "tNO",
                "AgreementNo": null,
                "AgreementRowNumber": null,
                "ActualBaseEntry": null,
                "ActualBaseLine": null,
                "DocEntry": 14,
                "Surpluses": 0.0,
                "DefectAndBreakup": 0.0,
                "Shortages": 0.0,
                "ConsiderQuantity": "tNO",
                "PartialRetirement": "tNO",
                "RetirementQuantity": 0.0,
                "RetirementAPC": 0.0,
                "ThirdParty": "tNO",
                "ExpenseType": null,
                "ReceiptNumber": null,
                "ExpenseOperationType": null,
                "FederalTaxID": null,
                "EnableReturnCost": "tNO",
                "ReturnCost": 0.0,
                "ReturnAction": -1,
                "ReturnReason": -1,
                "StgSeqNum": null,
                "StgEntry": null,
                "StgDesc": null,
                "UoMEntry": 0,
                "UoMCode": null,
                "InventoryQuantity": 0.0,
                "RemainingOpenInventoryQuantity": 0.0,
                "ParentLineNum": null,
                "Incoterms": 0,
                "TransportMode": 0,
                "ItemType": "dit_Item",
                "ChangeInventoryQuantityIndependently": "tNO",
                "FreeOfChargeBP": "tNO",
                "SACEntry": null,
                "HSNEntry": null,
                "GrossPrice": 400.0,
                "GrossTotal": 32483.0,
                "GrossTotalFC": 0.0,
                "GrossTotalSC": 10827.670,
                "NCMCode": -1,
                "ShipToCode": null,
                "ShipToDescription": null,
                "U_MSSL_CGP": null,
                "U_MSSL_CGD": null,
                "U_MSSL_INR": 0.0,
                "U_MSS_EMUN": null,
                "U_MSS_LINT": null,
                "U_MSS_FINT": null,
                "U_MSS_ETDO": null,
                "U_MSS_NREQ": null,
                "U_MSS_ESTDO": "P",
                "U_MSS_SLPU": null,
                "U_MSS_USRC": null,
                "U_MSS_FCRC": null,
                "U_MSS_HCRC": null,
                "U_MSS_CAIN": 0.0,
                "U_MSS_SOLI": null,
                "U_MSS_LINE": null,
                "LineTaxJurisdictions": [
                   {
                      "JurisdictionCode": "02",
                      "JurisdictionType": 7,
                      "TaxAmount": 0.0,
                      "TaxAmountSC": 0.0,
                      "TaxAmountFC": 0.0,
                      "TaxRate": 0.0,
                      "DocEntry": 14,
                      "LineNumber": 0,
                      "RowSequence": 0
                   }
                ],
                "ExportProcesses": [],
                "DocumentLineAdditionalExpenses": [],
                "WithholdingTaxLines": [],
                "SerialNumbers": [],
                "BatchNumbers": [],
                "CCDNumbers": [],
                "DocumentLinesBinAllocations": []
             }
          ],
     
     */
}
