
using System.Runtime.Serialization;
namespace SICER.EXT.TOSAP.Libreria.Models
{
    [DataContract]
    public class IExpense
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public IExpenseResult.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace IExpenseResult
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Id { get; set; }
            [DataMember]
            public int Index { get; set; }
            [DataMember]
            public string DocSubTypeName { get; set; }
            [DataMember]
            public string DocFolio { get; set; }
            [DataMember]
            public string DocDate { get; set; }
            [DataMember]
            public string DocCurr { get; set; }
            [DataMember]
            public decimal DocTotal { get; set; }
            [DataMember]
            public string DocTotalStr { get; set; }
            [DataMember]
            public int DocStatus { get; set; }
            [DataMember]
            public string DocStatusName { get; set; }
            [DataMember]
            public string SupplierName { get; set; }
            [DataMember]
            public string Comment { get; set; }
        }
    }
}
