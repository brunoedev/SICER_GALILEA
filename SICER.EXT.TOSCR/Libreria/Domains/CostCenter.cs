using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class CostCenter_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public string PrcCode { get; set; }
        [DataMember]
        public string PrcName { get; set; }
        [DataMember]
        public int DimCode { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }

    [DataContract]
    public class CostCenter : CostCenter_Base
    {
        [DataMember]
        public Company Company { get; set; }
    }
}
