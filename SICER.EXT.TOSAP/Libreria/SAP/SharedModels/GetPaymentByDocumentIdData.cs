using System;

namespace SICER.EXT.TOSAP.Libreria.SAP.SharedModels
{
    public class GetPaymentByDocumentIdData
    {
        public int DocEntry { get; set; }
        public string DocCurr { get; set; }
        public decimal SumApplied { get; set; }
        public decimal AppliedFC { get; set; }
        public decimal DocRate { get; set; }
        public string TrsfrAcct { get; set; }
        public DateTime? TrsfrDate { get; set; }
        public string TrsfrRef { get; set; }
        public string Comments { get; set; }
    }
}

//        public int DocEntry { get; set; }
//        public string DocCurr { get; set; }
//        public string SumApplied { get; set; }
//        public string AppliedFC { get; set; }
//        public string DocRate { get; set; }
//        public string TrsfrAcct { get; set; }
//        public DateTime TrsfrDate { get; set; }
//        public string TrsfrRef { get; set; }
//        public string Comments { get; set; }
