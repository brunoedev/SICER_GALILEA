using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models
{
    [DataContract]
    public class IFundRefund
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public IFundRefundResult.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace IFundRefundResult
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Id { get; set; }
            [DataMember]
            public int Index { get; set; }
            [DataMember]
            public string FndRfndCod { get; set; }
            [DataMember]
            public string FndRfndName { get; set; }
            [DataMember]
            public string FundCode { get; set; }
            [DataMember]
            public int Status { get; set; }
            [DataMember]
            public string StatusName { get; set; }
            [DataMember]
            public string Currency { get; set; }
            [DataMember]
            public decimal RefundTotal { get; set; }
            [DataMember]
            public string RefundTotalStr { get; set; }
            [DataMember]
            public string FndRfndAt { get; set; }
        }
    }
}
