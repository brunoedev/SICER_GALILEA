using System.Runtime.Serialization;


namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class FundReqTrace_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdFundRequest { get; set; }
        [DataMember]
        public int IdUser { get; set; }
        [DataMember]
        public System.DateTime Date { get; set; }
        [DataMember]
        public int Level { get; set; }
        [DataMember]
        public int Status { get; set; }
        [DataMember]
        public string Summary { get; set; }
        [DataMember]
        public string Comment { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }

    public class FundReqTrace : FundReqTrace_Base
    {
        [DataMember]
        public virtual FundRequest FundRequest { get; set; }
        [DataMember]
        public virtual User User { get; set; }
    }
}
