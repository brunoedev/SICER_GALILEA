using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TONOTICE.Libreria.Domains
{
    [DataContract]
    public class Fund_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public Nullable<int> IdFundRequest { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public Nullable<int> IdBPartner { get; set; }
        [DataMember]
        public Nullable<int> IdTpFund { get; set; }
        [DataMember]
        public int IdOwnUser { get; set; }
        [DataMember]
        public string FundCode { get; set; }
        [DataMember]
        public string FundName { get; set; }
        [DataMember]
        public string Comments { get; set; }
        [DataMember]
        public decimal FundAmntFC { get; set; }
        [DataMember]
        public decimal FundAmnt { get; set; }
        [DataMember]
        public string AccountCode { get; set; }
        [DataMember]
        public Nullable<decimal> DepositsFC { get; set; }
        [DataMember]
        public Nullable<decimal> Deposits { get; set; }
        [DataMember]
        public Nullable<decimal> ChargesFC { get; set; }
        [DataMember]
        public Nullable<decimal> Charges { get; set; }
        [DataMember]
        public Nullable<decimal> Balance { get; set; }
        [DataMember]
        public int Status { get; set; }
        [DataMember]
        public Nullable<int> SubStatus { get; set; }
        [DataMember]
        public string FundCurr { get; set; }
        //[DataMember]
        //public Nullable<decimal> ExchRate { get; set; }
        [DataMember]
        public bool IsFlexible { get; set; }
        [DataMember]
        public bool IsAutoDep { get; set; }
        [DataMember]
        public bool IsAutoBlock { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DueDate { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DebitAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> OpeningDate { get; set; }
        [DataMember]
        public Nullable<System.DateTime> ClosingDate { get; set; }
        [DataMember]
        public int FundType { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_1 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_2 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_3 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_4 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DteUsFldVls_5 { get; set; }
        [DataMember]
        public string StrUsFldVls_1 { get; set; }
        [DataMember]
        public string StrUsFldVls_2 { get; set; }
        [DataMember]
        public string StrUsFldVls_3 { get; set; }
        [DataMember]
        public string StrUsFldVls_4 { get; set; }
        [DataMember]
        public string StrUsFldVls_5 { get; set; }
        [DataMember]
        public string StrUsFldVls_6 { get; set; }
        [DataMember]
        public string StrUsFldVls_7 { get; set; }
        [DataMember]
        public string StrUsFldVls_8 { get; set; }
        [DataMember]
        public string StrUsFldVls_9 { get; set; }
        [DataMember]
        public string StrUsFldVls_10 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_1 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_2 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_3 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_4 { get; set; }
        [DataMember]
        public Nullable<int> IntUsFldVls_5 { get; set; }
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
    public class Fund : Fund_Base
    {
        //[DataMember]
        //public BPartner BPartner { get; set; }
        [DataMember]
        public Company Company { get; set; }
        //[DataMember]
        //public List<ExpReport> ExpReport { get; set; }
        //[DataMember]
        //public FundRequest FundRequest { get; set; }
        [DataMember]
        public User User { get; set; }
        //[DataMember]
        //public User User1 { get; set; }
        //[DataMember]
        //public Policy Policy { get; set; }
        //[DataMember]
        //public TpFund TpFund { get; set; }
        //[DataMember]
        //public List<FundRefund> FundRefund { get; set; }
        //[DataMember]
        //public List<FundTransac> FundTransac { get; set; }
    }
}
