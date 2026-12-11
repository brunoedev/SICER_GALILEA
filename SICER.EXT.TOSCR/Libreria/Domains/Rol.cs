using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class Rol_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string RoleName { get; set; }
        [DataMember]
        public string RoleDesc { get; set; }
        [DataMember]
        public bool ItsForTpFuns { get; set; }

    }
    [DataContract]
    public class Rol : Rol_Base
    {
        [DataMember]
        public List<UserRolPerm> UserRolPerm { get; set; }
    }
}
