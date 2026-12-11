using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class Tax_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public string TaxCode { get; set; }
        [DataMember]
        public string TaxName { get; set; }
        [DataMember]
        public int TaxType { get; set; }
        [DataMember]
        public decimal PrctBsAmnt { get; set; }
        [DataMember]
        public string RetCategory { get; set; }
        [DataMember]
        public string RetBaseType { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public int IdCreaUser { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
        [DataMember]
        public bool OthrtTxsDetrac { get; set; }
        [DataMember]
        public bool OthrTxsAct { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }

    [DataContract]
    public class Tax : Tax_Base
    {
        [DataMember]
        public Policy Policy { get; set; }
        //[DataMember]
        //public User User { get; set; }

    }
}
