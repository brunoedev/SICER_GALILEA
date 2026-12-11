using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models
{
    [DataContract]
    class FundModelView
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string StatusName { get; set; }
        [DataMember]
        public string FundCode { get; set; }
        [DataMember]
        public string FundName { get; set; }
        [DataMember]
        public string Owner { get; set; }
        [DataMember]
        public string FundType { get; set; }
        [DataMember]
        public string Balance { get; set; }
    }
}
