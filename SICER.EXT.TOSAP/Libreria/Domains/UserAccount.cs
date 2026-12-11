using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class UserAccount
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdUser { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public string AccountCode { get; set; }
        [DataMember]
        public string Currency { get; set; }
    }
}
