using System.Runtime.Serialization;

namespace SICER.EXT.TONOTICE.Libreria.Models
{
    [DataContract]
    public class MailModel
    {
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public string From { get; set; }
        [DataMember]
        public string To { get; set; }
        [DataMember]
        public string ToName { get; set; }
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public int TypeMessage { get; set; }
        [DataMember]
        public string Subject { get; set; }
        [DataMember]
        public string[] BodyMessage { get; set; }
        [DataMember]
        public string LinkApproval { get; set; }
        [DataMember]
        public string LinkReject { get; set; }
        [DataMember]
        public string CodStatus { get; set; }
        [DataMember]
        public string TextStatus { get; set; }
        [DataMember]
        public string CodTransac { get; set; }
        [DataMember]
        public string LinkWeb { get; set; }
        [DataMember]
        public string LinkLogo { get; set; }
    }
}
