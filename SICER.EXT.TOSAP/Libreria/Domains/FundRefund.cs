using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class FundRefund_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public int IdFund { get; set; }
        [DataMember]
        public string FndRfndCod { get; set; }
        [DataMember]
        public string FndRfndName { get; set; }
        [DataMember]
        public string AcctCode { get; set; }
        [DataMember]
        public string Currency { get; set; }
        [DataMember]
        public Nullable<decimal> ExchRate { get; set; }
        [DataMember]
        public int PaymentMethod { get; set; }
        [DataMember]
        public System.DateTime FndRfndAt { get; set; }
        [DataMember]
        public string OperationCode { get; set; }
        [DataMember]
        public string Comments { get; set; }
        [DataMember]
        public int Status { get; set; }
        [DataMember]
        public decimal RefundTotal { get; set; }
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
        [DataMember]
        public int StatusSAP { get; set; }
    }


    [DataContract]
    public class FundRefund : FundRefund_Base
    {
        //[DataMember]
        //public Company Company { get; set; }
        //[DataMember]
        //public List<Expense> Expense { get; set; }
        [DataMember]
        public Fund Fund { get; set; }
        //[DataMember]
        //public User User { get; set; }

    }

    [DataContract]
    public class FundRefundWithExpenses : FundRefund
    {
        public FundRefundWithExpenses()
        {
            Expenses = new List<Expense>();
        }

        [DataMember]
        public List<Expense> Expenses { get; set; }
    }
}
