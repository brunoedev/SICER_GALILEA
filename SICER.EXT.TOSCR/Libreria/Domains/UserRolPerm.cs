using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class UserRolPerm_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public int IdUser { get; set; }
        [DataMember]
        public int IdRole { get; set; }
        [DataMember]
        public int IdPerm { get; set; }

        [DataMember]
        public bool CanCreate { get; set; }
        [DataMember]
        public bool CanRead { get; set; }
        [DataMember]
        public bool CanUpdate { get; set; }
        [DataMember]
        public bool CanDelete { get; set; }
    }

    [DataContract]
    public class UserRolPerm : UserRolPerm_Base
    {
        [DataMember]
        public Company Company { get; set; }
        [DataMember]
        public Permission Permission { get; set; }
        [DataMember]
        public Rol Rol { get; set; }
        [DataMember]
        public User User { get; set; }

    }
}
