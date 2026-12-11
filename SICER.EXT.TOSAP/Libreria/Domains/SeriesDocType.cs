using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class SeriesDocType_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public string DocType { get; set; }
        [DataMember]
        public string DocSerie { get; set; }
        [DataMember]
        public int DocSubType { get; set; }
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
    public class SeriesDocType : SeriesDocType_Base
    {
        [DataMember]
        public Policy Policy { get; set; }
        //[DataMember]
        //public User User { get; set; }

    }
}
