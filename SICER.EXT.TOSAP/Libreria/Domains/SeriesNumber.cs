using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class SeriesNumber
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public int Year { get; set; }
        [DataMember]
        public string FolioPref { get; set; }
        [DataMember]
        public int InitialNumber { get; set; }
        [DataMember]
        public int NextNumber { get; set; }
        [DataMember]
        public int FinalNumber { get; set; }
        [DataMember]
        public int DocumentType { get; set; }
        [DataMember]
        public int DocSubType { get; set; }
        [DataMember]
        public Nullable<int> DocumentSeries { get; set; }
        [DataMember]
        public int NumeralLength { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
        [DataMember]
        public int SeriesGroup { get; set; }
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
}
