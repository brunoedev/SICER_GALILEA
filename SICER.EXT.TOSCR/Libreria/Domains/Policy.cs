using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class Policy_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string AcctCode { get; set; }
        [DataMember]
        public Nullable<int> CashFlowItem { get; set; }
        [DataMember]
        public string Currency { get; set; }
        [DataMember]
        public Nullable<bool> ActRateOfChange { get; set; }
        [DataMember]
        public string TempMobility { get; set; }
        [DataMember]
        public Nullable<decimal> AmtMaxMobility { get; set; }
        [DataMember]
        public Nullable<bool> ActCostCentDim1 { get; set; }
        [DataMember]
        public Nullable<bool> ActCostCentDim2 { get; set; }
        [DataMember]
        public Nullable<bool> ActCostCentDim3 { get; set; }
        [DataMember]
        public Nullable<bool> ActCostCentDim4 { get; set; }
        [DataMember]
        public Nullable<bool> ActCostCentDim5 { get; set; }
        [DataMember]
        public Nullable<bool> ActProject { get; set; }
        [DataMember]
        public bool ShowCcDst2 { get; set; }
        [DataMember]
        public bool ShowProjDst2 { get; set; }
        [DataMember]
        public bool IsTpFundPolicy { get; set; }
        [DataMember]
        public string BridgeAccount { get; set; }
        [DataMember]
        public bool EnableDetTool { get; set; }
        [DataMember]
        public bool EnableTaxTool { get; set; }
        [DataMember]
        public bool ShowOtherTaxes { get; set; }
        [DataMember]
        public Nullable<int> DaysToExpire { get; set; }
        [DataMember]
        public bool IsActive { get; set; }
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
    public class Policy : Policy_Base
    {
        [DataMember]
        public List<AddField> AddField { get; set; }
        [DataMember]
        public List<Category> Category { get; set; }
        [DataMember]
        public Company Company { get; set; }
        [DataMember]
        public List<Expense> Expense { get; set; }
        [DataMember]
        public List<ExpReport> ExpReport { get; set; }
        [DataMember]
        public List<Fund> Fund { get; set; }
        [DataMember]
        public List<FundRequest> FundRequest { get; set; }
        //[DataMember] 
        //public User User { get; set; }
        [DataMember]
        public List<SeriesDocType> SeriesDocType { get; set; }
        [DataMember]
        public List<Tax> Tax { get; set; }
        [DataMember]
        public List<TpFund> TpFund { get; set; }
        [DataMember]
        public List<UserPolicy> UserPolicy { get; set; }
        [DataMember]
        public List<Workflow> Workflow { get; set; }
    }
}
