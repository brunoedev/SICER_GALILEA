using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class ServiceActivity
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public Nullable<int> IdActivity { get; set; }
        [DataMember]
        public int ActivityType { get; set; }
        [DataMember]
        public int ObjectType { get; set; }
        [DataMember]
        public int ObjectSubType { get; set; }
        [DataMember]
        public Nullable<int> ObjectID { get; set; }
        [DataMember]
        public string ActivityCode { get; set; }
        [DataMember]
        public string ActivityMessage { get; set; }
        //[DataMember]
        //public System.DateTime ExecutionDate { get; set; }
        [DataMember]
        public bool IsHidden { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }
    }
}
