using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TONOTICE.Libreria.Domains
{
    [DataContract]
    public class Workflow_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public Nullable<int> ApproverId { get; set; }
        [DataMember]
        public string ApprovName { get; set; }
        [DataMember]
        public string ApprovEmail { get; set; }
        [DataMember]
        public int Level { get; set; }
        [DataMember]
        public Nullable<decimal> RestrAmount { get; set; }
        [DataMember]
        public string RestrExtrAId { get; set; }
        [DataMember]
        public string RestrExtrAEmail { get; set; }
        [DataMember]
        public bool CanApprove { get; set; }
        [DataMember]
        public bool CanEditRep { get; set; }
        [DataMember]
        public bool CanEditExp { get; set; }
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
    public class Workflow : Workflow_Base
    {
        //[DataMember]
        //public Company Company { get; set; }
        //[DataMember]
        //public Policy Policy { get; set; }
        //[DataMember]
        //public User User { get; set; }

    }
}
