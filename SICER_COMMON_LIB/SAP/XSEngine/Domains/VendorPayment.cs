using SICER.COMMON.SAP.Commons.SharedModels;
using System;
using System.Collections.Generic;

namespace SICER.COMMON.SAP.XSEngine.Domains
{
    public class GetPaymentByDocumentId
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public List<GetPaymentByDocumentIdData> data { get; set; }
        public int size { get; set; }
    }

    //namespace GetPaymentResultDet
    //{
    //    public class Datum
    //    {
    //        public int DocEntry { get; set; }
    //        public string DocCurr { get; set; }
    //        public string SumApplied { get; set; }
    //        public string AppliedFC { get; set; }
    //        public string DocRate { get; set; }
    //        public string TrsfrAcct { get; set; }
    //        public DateTime TrsfrDate { get; set; }
    //        public string TrsfrRef { get; set; }
    //        public string Comments { get; set; }
    //    }
    //}

}
