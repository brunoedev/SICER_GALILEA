using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public partial class FundTransacDet
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdFundTransac { get; set; }
        [DataMember]
        public System.DateTime IntegrationDate { get; set; }
        [DataMember]
        public string IntegrationCode { get; set; }
        [DataMember]
        public int IntegrationType { get; set; }
        [DataMember]
        public Nullable<int> IdExpense { get; set; }
        [DataMember]
        public Nullable<int> IdExpReport { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public int IdCreaUser { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }
        [DataMember]
        public bool IsPayNoDoc { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }
}
