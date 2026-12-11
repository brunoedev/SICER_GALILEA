using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TONOTICE.Libreria.Domains
{
    [DataContract]
    public class User_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public Nullable<int> IdPolicy { get; set; }
        [DataMember]
        public string Password { get; set; }
        [DataMember]
        public string EmployCod { get; set; }
        [DataMember]
        public int? EmployCod2 { get; set; }
        [DataMember]
        public string LicTradNum { get; set; }
        [DataMember]
        public string AliasName { get; set; }
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Department { get; set; }
        [DataMember]
        public string Position { get; set; }
        [DataMember]
        public string CostCntr1 { get; set; }
        [DataMember]
        public string CostCntr2 { get; set; }
        [DataMember]
        public string CostCntr3 { get; set; }
        [DataMember]
        public string CostCntr4 { get; set; }
        [DataMember]
        public string CostCntr5 { get; set; }
        [DataMember]
        public string Project { get; set; }
        [DataMember]
        public bool CanEditFundReq { get; set; }
        [DataMember]
        public bool CanSndLstLevTp1 { get; set; }
        [DataMember]
        public bool CanSndLstLevTp2 { get; set; }
        [DataMember]
        public bool CanSndLstLevTp3 { get; set; }
        [DataMember]
        public bool CanReqByAnthrU { get; set; }
        [DataMember]
        public bool CanSelectApprov { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
        [DataMember]
        public Nullable<System.DateTime> LastLogin { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public Nullable<int> IdCreaUser { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
    }

    [DataContract]
    public class User : User_Base
    {
        //[DataMember]
        //public List<Company> Company { get; set; }
        //[DataMember]
        //public List<Currency> Currency { get; set; }
        //[DataMember]
        //public List<Expense> Expense { get; set; }
        //[DataMember]
        //public List<ExpReport> ExpReport { get; set; }
        //[DataMember]
        //public List<ExpRepoTrace> ExpRepoTrace { get; set; }
        //[DataMember]
        //public List<ExpTrace> ExpTrace { get; set; }
        //[DataMember]
        //public List<File> File { get; set; }
        [DataMember]
        public List<Fund> Fund { get; set; }
        //[DataMember]
        //public List<Fund> Fund1 { get; set; }
        //[DataMember]
        //public List<FundRefund> FundRefund { get; set; }
        //[DataMember]
        //public List<FundRequest> FundRequest { get; set; }
        //[DataMember]
        //public List<FundRequest> FundRequest1 { get; set; }
        //[DataMember]
        //public List<Policy> Policy { get; set; }
        //[DataMember]
        //public List<SeriesDocType> SeriesDocType { get; set; }
        //[DataMember]
        //public List<Tax> Tax { get; set; }
        //[DataMember]
        //public List<TpFund> TpFund { get; set; }
        //[DataMember]
        //public List<UserAccount> UserAccount { get; set; }
        //[DataMember]
        //public List<UserPolicy> UserPolicy { get; set; }
        //[DataMember]
        //public List<UserRolPerm> UserRolPerm { get; set; }
        //[DataMember]
        //public List<Workflow> Workflow { get; set; }
        //[DataMember]
        //public List<FundReqTrace> FundReqTrace { get; set; }

        //[DataMember]
        //public List<AddField> AddField { get; set; }
        //[DataMember]
        //public List<AddFieldDetail> AddFieldDetail { get; set; }
        //[DataMember]
        //public List<BPartner> BPartner { get; set; }
        //[DataMember]
        //public List<Category> Category { get; set; }


    }
}
