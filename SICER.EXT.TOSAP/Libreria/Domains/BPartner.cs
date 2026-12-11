using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class BPartner_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public string CardName { get; set; }
        [DataMember]
        public string CardType { get; set; }
        [DataMember]
        public string CardSubType { get; set; }
        [DataMember]
        public string LicTradNum { get; set; }
        [DataMember]
        public string CmpPrivate { get; set; }
        [DataMember]
        public Nullable<int> Series { get; set; }
        [DataMember]
        public Nullable<int> GroupCode { get; set; }
        [DataMember]
        public string Address { get; set; }
        [DataMember]
        public string City { get; set; }
        [DataMember]
        public string County { get; set; }
        [DataMember]
        public string StateCode { get; set; }
        [DataMember]
        public string Country { get; set; }
        [DataMember]
        public Nullable<bool> U_MSSL_BEC { get; set; }
        [DataMember]
        public Nullable<bool> U_MSSL_BCC { get; set; }
        [DataMember]
        public Nullable<bool> U_MSSL_BCD { get; set; }
        [DataMember]
        public Nullable<bool> U_MSSL_BAR { get; set; }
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
        public bool IsDeleted { get; set; }
        [DataMember]
        public string CardCode { get; set; }
        [DataMember]
        public int PaidMethod { get; set; }

    }


    [DataContract]
    public class BPartner : BPartner_Base
    {
        [DataMember]
        public Company Company { get; set; }
        //[DataMember]
        //public  User User { get; set; }
        [DataMember]
        public List<Expense> Expense { get; set; }
        //[DataMember]
        //public List<Fund> Fund { get; set; }
        //[DataMember]
        //public  List<FundRequest> FundRequest { get; set; }
        [DataMember]
        public List<TpFund> TpFund { get; set; }

    }
}
