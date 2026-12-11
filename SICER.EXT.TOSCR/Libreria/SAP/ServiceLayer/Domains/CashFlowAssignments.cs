namespace SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains
{
    public class CashFlowAssignments
    {
        //public string AmountLC { get; set; }
        //public string PaymentMeans { get; set; }

        public int? CashFlowAssignmentsID { get; set; }
        public int? CashFlowLineItemID { get; set; }
        public decimal? Credit { get; set; }
        public string PaymentMeans { get; set; }
        public object CheckNumber { get; set; }
        public decimal? AmountLC { get; set; }
        public decimal? AmountFC { get; set; }
        public int? JDTLineId { get; set; }
    }
}
