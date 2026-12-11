
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models
{
    [DataContract]
    public class ITpFund
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public ITpFundResult.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace ITpFundResult
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Id { get; set; }
            [DataMember]
            public int Index { get; set; }
            [DataMember]
            public string TpFundCode { get; set; }
            [DataMember]
            public string TpFundName { get; set; }
            //[DataMember]
            //public string TpFundType { get; set; }
            [DataMember]
            public string TpFundTypeName { get; set; }
            [DataMember]
            public string ClientName { get; set; }
            [DataMember]
            public string OrderCode { get; set; }
            [DataMember]
            public string OrderName { get; set; }
            [DataMember]
            public string FundCurr { get; set; }
            [DataMember]
            public int Status { get; set; }
            [DataMember]
            public string StatusName { get; set; }
            [DataMember]
            public decimal Balance { get; set; }
            [DataMember]
            public string BalanceStr { get; set; }
            [DataMember]
            public decimal CommitBalance { get; set; }
            [DataMember]
            public string CommitBalanceStr { get; set; }
            [DataMember]
            public string CreatedAt { get; set; }
        }
    }
}
