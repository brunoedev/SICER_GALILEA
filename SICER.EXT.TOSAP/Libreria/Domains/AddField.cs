using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class AddField_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public int Type { get; set; }
        [DataMember]
        public Nullable<int> Size { get; set; }
        [DataMember]
        public bool Validation { get; set; }
        [DataMember]
        public string DefaultValue { get; set; }
        [DataMember]
        public bool Obligatoryfield { get; set; }
        [DataMember]
        public bool HiddenField { get; set; }
        [DataMember]
        public string Instructions { get; set; }
        [DataMember]
        public int ShowIn { get; set; }
        [DataMember]
        public string UsFldVls { get; set; }
        [DataMember]
        public string UserFieldSbo { get; set; }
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

    public class AddField : AddField_Base
    {
        //[DataMember]
        //public User User { get; set; }
        [DataMember]
        public Policy Policy { get; set; }
        [DataMember]
        public List<AddFieldDetail> AddFieldDetail { get; set; }
    }
}
