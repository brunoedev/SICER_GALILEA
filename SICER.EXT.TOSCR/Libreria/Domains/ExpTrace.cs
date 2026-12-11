using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class ExpTrace_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdExpense { get; set; }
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

    [DataContract]
    public class ExpTrace : ExpTrace_Base
    {
        [DataMember]
        public Expense Expense { get; set; }
        [DataMember]
        public User User { get; set; }
    }
}
