
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models
{
    [DataContract]
    public class IFund
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public IFundResult.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace IFundResult
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Id { get; set; }
            [DataMember]
            public int Index { get; set; }
            [DataMember]
            public int Status { get; set; }
            [DataMember]
            public string StatusName { get; set; }
            [DataMember]
            public string FundCode { get; set; }
            [DataMember]
            public string FundName { get; set; }
            [DataMember]
            public int FundType { get; set; }
            [DataMember]
            public string FundTypeName { get; set; }
            [DataMember]
            public string FundCurr { get; set; }
            [DataMember]
            public decimal Balance { get; set; }
            [DataMember]
            public string BalanceStr { get; set; }
            [DataMember]
            public string CreatedAt { get; set; }
            [DataMember]
            public string OwnerName { get; set; }

        }
    }
}
