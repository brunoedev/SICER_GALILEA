using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class Account_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public string AcctCode { get; set; }
        [DataMember]
        public string FormatCode { get; set; }
        [DataMember]
        public string AcctName { get; set; }
        [DataMember]
        public string ActCurr { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }

    [DataContract]
    public class Account : Account_Base
    {
        [DataMember]
        public Company Company { get; set; }
    }
}
