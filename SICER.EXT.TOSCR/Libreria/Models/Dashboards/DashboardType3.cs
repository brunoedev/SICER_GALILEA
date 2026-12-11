using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models.Dashboards
{
    [DataContract]
    public class DashboardType3
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public ExpensesByCategory ExpensesByCategory { get; set; }
    }

    public class ExpensesByCategory
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public ExpensesByCategoryData.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace ExpensesByCategoryData
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public decimal ExpDocTotal { get; set; }
            [DataMember]
            public string StrExpDocTotal { get; set; }
            //[DataMember]
            //public DateTime ExpDocDate { get; set; }
            [DataMember]
            public string StrDatePeriod { get; set; }
            //[DataMember]
            //public int CategoryId { get; set; }
            [DataMember]
            public string CategoryName { get; set; }
        }
    }
}
