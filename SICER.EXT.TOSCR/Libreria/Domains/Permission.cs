using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class Permission_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string PermName { get; set; }
        [DataMember]
        public string PermDesc { get; set; }
        [DataMember]
        public string ControllerName { get; set; }
    }

    [DataContract]
    public class Permission : Permission_Base
    {
        [DataMember]
        public List<UserRolPerm> UserRolPerm { get; set; }
    }
}
