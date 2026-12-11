using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class AddFieldDetail_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdAddField { get; set; }
        [DataMember]
        public int Position { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public string Description { get; set; }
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
    public class AddFieldDetail : AddFieldDetail_Base
    {
        [DataMember]
        public AddField AddField { get; set; }
        //[DataMember]
        //public User User { get; set; }
    }
}
