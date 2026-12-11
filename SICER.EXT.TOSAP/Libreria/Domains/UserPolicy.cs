using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class UserPolicy_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public int IdUser { get; set; }
    }

    [DataContract]
    public class UserPolicy : UserPolicy_Base
    {
        [DataMember]
        public Policy Policy { get; set; }
        [DataMember]
        public User User { get; set; }
    }
}
