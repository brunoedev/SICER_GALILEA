using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class Currency_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public string CurrCode { get; set; }
        [DataMember]
        public string CurrName { get; set; }
        [DataMember]
        public string ISOCurrCod { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public System.DateTime UpdateAt { get; set; }
        [DataMember]
        public int IdCreaUser { get; set; }
        [DataMember]
        public int IdUpdUser { get; set; }
        [DataMember]
        public bool IsMainCurr { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }

    }


    [DataContract]
    public class Currency : Currency_Base
    {
        [DataMember]
        public Company Company { get; set; }
        //[DataMember]
        //public User User { get; set; }

    }
}
