
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models
{
    [DataContract]
    public class IFundRequest
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public List<IFundRequestResult.Data> data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace IFundRequestResult
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Id { get; set; }
            [DataMember]
            public Nullable<long> Index { get; set; }
            [DataMember]
            public string ReqTypeName { get; set; }
            [DataMember]
            public string ReqCode { get; set; }
            [DataMember]
            public string ReqName { get; set; }
            [DataMember]
            public string ReqDate { get; set; }
            [DataMember]
            public string ReqCurr { get; set; }
            [DataMember]
            public decimal ReqTotal { get; set; }
            [DataMember]
            public string ReqTotalStr { get; set; }
            [DataMember]
            public int ReqStatus { get; set; }
            [DataMember]
            public string ReqStatusName { get; set; }
            [DataMember]
            public int ReqSubStatus { get; set; }
            [DataMember]
            public string ReqSubStatusName { get; set; }
            [DataMember]
            public string ClientName { get; set; }
            [DataMember]
            public string TpFundCode { get; set; }
            [DataMember]
            public string OwnerName { get; set; }
            [DataMember]
            public string Comment { get; set; }
        }
    }
}
