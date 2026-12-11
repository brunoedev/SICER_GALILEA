
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models
{
    [DataContract]
    public class IExpReport
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public List<IExpReportResult.Data> data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace IExpReportResult
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Id { get; set; }
            [DataMember]
            public Nullable<long> Index { get; set; }
            [DataMember]
            public string RepNbr { get; set; }
            [DataMember]
            public string RepTitle { get; set; }
            [DataMember]
            public string RepTypeName { get; set; }
            [DataMember]
            public string RepDate { get; set; }
            [DataMember]
            public string RepCurr { get; set; }
            [DataMember]
            public decimal RepTotal { get; set; }
            [DataMember]
            public string RepTotalStr { get; set; }
            [DataMember]
            public int RepStatus { get; set; }
            [DataMember]
            public string RepStatusName { get; set; }
            [DataMember]
            public string FundCode { get; set; }
            [DataMember]
            public string Comments { get; set; }
            [DataMember]
            public string RequestUserName { get; set; }
            //[DataMember]
            //public Nullable<long> row_count { get; set; }
        }
    }
}
