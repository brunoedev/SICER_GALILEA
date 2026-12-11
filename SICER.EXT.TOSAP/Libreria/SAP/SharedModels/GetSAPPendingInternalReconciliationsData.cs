using System;

namespace SICER.EXT.TOSAP.Libreria.SAP.SharedModels
{
    public class GetSAPPendingInternalReconciliationsData
    {
        public int ReconNum { get; set; }
        public string TpFundCode { get; set; }
        public DateTime ReconDate { get; set; }
        public string Account { get; set; }
        public int TransId { get; set; }
        public int SrcObjAbs { get; set; }
        public string ReconSum { get; set; }
        public string ReconSumFC { get; set; }
        public string FrgnCurr { get; set; }
    }
}
