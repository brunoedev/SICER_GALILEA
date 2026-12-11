using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class TpFundTransac_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public int IdTpFund { get; set; }
        [DataMember]
        public string AccountCode { get; set; }
        [DataMember]
        public string TransCurr { get; set; }
        [DataMember]
        public System.DateTime TransDate { get; set; }
        [DataMember]
        public Nullable<decimal> TransRate { get; set; }
        [DataMember]
        public int TransType { get; set; }
        [DataMember]
        public int TransSubType { get; set; }
        [DataMember]
        public int PaymentMethod { get; set; }
        [DataMember]
        public string OperationCode { get; set; }
        [DataMember]
        public decimal Debit { get; set; }
        [DataMember]
        public decimal Credit { get; set; }
        [DataMember]
        public decimal FCDebit { get; set; }
        [DataMember]
        public decimal FCCredit { get; set; }
        [DataMember]
        public decimal TransAmnt { get; set; }
        [DataMember]
        public decimal FCTransAmnt { get; set; }
        [DataMember]
        public string Comment { get; set; }
        [DataMember]
        public Nullable<int> IdExpense { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public int IdCreaUser { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }

        [DataMember]
        public bool IsIntegrated { get; set; }
        [DataMember]
        public Nullable<System.DateTime> IntegrationDate { get; set; }
        [DataMember]
        public string IntegrationCode { get; set; }
        [DataMember]
        public Nullable<int> IntegrationType { get; set; }
        [DataMember]
        public string PaymentDocEntry { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }

    [DataContract]
    public class TpFundTransac : TpFundTransac_Base
    {
        [DataMember]
        public TpFund TpFund { get; set; }

    }
}
