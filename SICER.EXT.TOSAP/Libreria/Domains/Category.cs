using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class Category_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public string CategName { get; set; }
        [DataMember]
        public string CategCode { get; set; }
        [DataMember]
        public string CatGroup { get; set; }
        [DataMember]
        public string CatGrpCode { get; set; }
        [DataMember]
        public string AcctCode { get; set; }
        [DataMember]
        public int DocSubType { get; set; }
        [DataMember]
        public string AdditionalCode { get; set; }
        [DataMember]
        public string Instructions { get; set; }
        [DataMember]
        public bool IsForMobility { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public int IdCreaUser { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }

    [DataContract]
    public class Category : Category_Base
    {
        //[DataMember]
        //public User User { get; set; }
        [DataMember]
        public Policy Policy { get; set; }
        [DataMember]
        public List<Expense> Expense { get; set; }

    }
}
