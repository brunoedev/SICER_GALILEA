using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class FundRequest_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public Nullable<int> IdBPartner { get; set; }
        [DataMember]
        public Nullable<int> IdTpFund { get; set; }
        [DataMember]
        public int IdOwnUser { get; set; }
        [DataMember]
        public int FundType { get; set; }
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string FundCurr { get; set; }
        [DataMember]
        public Nullable<decimal> ExchRate { get; set; }
        [DataMember]
        public decimal FundAmntFC { get; set; }
        [DataMember]
        public decimal FundAmnt { get; set; }
        [DataMember]
        public decimal DeliveredAmnt { get; set; }
        [DataMember]
        public decimal PendingAmnt { get; set; }
        [DataMember]
        public string Comments { get; set; }
        [DataMember]
        public Nullable<int> IdApprover { get; set; }
        [DataMember]
        public string ApprovName { get; set; }
        [DataMember]
        public string ApprovEmail { get; set; }
        [DataMember]
        public int Status { get; set; }
        [DataMember]
        public int SubStatus { get; set; }
        [DataMember]
        public Nullable<System.DateTime> SendDate { get; set; }
        [DataMember]
        public Nullable<System.DateTime> CloseDate { get; set; }
        [DataMember]
        public string OrderCode { get; set; }
        [DataMember]
        public string OrderName { get; set; }
        [DataMember]
        public string SupplierCode { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public int IdCreaUser { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }

    [DataContract]
    public class FundRequest : FundRequest_Base
    {
        //[DataMember]
        //public BPartner BPartner { get; set; }
        [DataMember]
        public Company Company { get; set; }
        //[DataMember]
        //public List<Fund> Fund { get; set; }
        [DataMember]
        public List<FundReqTrace> FundReqTrace { get; set; }
        [DataMember]
        public User User { get; set; }
        //[DataMember]
        //public User User1 { get; set; }
        [DataMember]
        public Policy Policy { get; set; }
        //[DataMember]
        //public TpFund TpFund { get; set; }
    }
}
