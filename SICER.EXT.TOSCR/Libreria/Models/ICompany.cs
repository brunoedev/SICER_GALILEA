
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models
{
    [DataContract]
    public class ICompany
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public ICompanyResult.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace ICompanyResult
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Id { get; set; }
            [DataMember]
            public int Index { get; set; }
            [DataMember]
            public string CompanyCod { get; set; }
            [DataMember]
            public string CompanyName { get; set; }
            [DataMember]
            public string CompanyAddress { get; set; }
            [DataMember]
            public string E_mail { get; set; }
            [DataMember]
            public string Phone1 { get; set; }
            [DataMember]
            public string Phone2 { get; set; }
            [DataMember]
            public string CreatedAt { get; set; }
        }
    }
}
