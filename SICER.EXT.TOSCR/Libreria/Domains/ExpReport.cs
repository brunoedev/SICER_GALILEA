using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Domains
{
    [DataContract]
    public class ExpReport_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public int IdPolicy { get; set; }
        [DataMember]
        public Nullable<int> IdFund { get; set; }
        [DataMember]
        public Nullable<int> IdBPartner { get; set; }
        [DataMember]
        public int IdRequestUser { get; set; }
        [DataMember]
        public Nullable<int> IdTpFund { get; set; }
        [DataMember]
        public int Type { get; set; }
        [DataMember]
        public string Title { get; set; }
        [DataMember]
        public string ReportNbr { get; set; }
        [DataMember]
        public string Comments { get; set; }
        [DataMember]
        public int Status { get; set; }
        [DataMember]
        public Nullable<System.DateTime> SendDate { get; set; }
        [DataMember]
        public Nullable<System.DateTime> CloseDate { get; set; }
        [DataMember]
        public decimal ReportTotal { get; set; }
        [DataMember]
        public decimal RepTtlApprvd { get; set; }
        [DataMember]
        public string Currency { get; set; }
        [DataMember]
        public string AccountCode { get; set; }
        [DataMember]
        public System.DateTime TransDate { get; set; }
        [DataMember]
        public string TransCurr { get; set; }
        [DataMember]
        public Nullable<decimal> TransRate { get; set; }
        [DataMember]
        public int PaymentMethod { get; set; }
        [DataMember]
        public string OperationCode { get; set; }
        [DataMember]
        public decimal TransAmnt { get; set; }
        [DataMember]
        public decimal FCTransAmnt { get; set; }
        [DataMember]
        public decimal SCTransAmnt { get; set; }
        [DataMember]
        public string Comment { get; set; }
        [DataMember]
        public string OrderCode { get; set; }
        [DataMember]
        public string OrderName { get; set; }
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
    public class ExpReport : ExpReport_Base
    {
        [DataMember]
        public Company Company { get; set; }
        //[DataMember]
        //public List<Expense> Expense { get; set; }
        [DataMember]
        public User User { get; set; }
        //[DataMember]
        //public Fund Fund { get; set; }
        [DataMember]
        public Policy Policy { get; set; }
        [DataMember]
        public List<ExpRepoTrace> ExpRepoTrace { get; set; }
        //[DataMember]
        //public List<File> File { get; set; }

        [DataMember]
        public BPartner BPartner { get; set; }

    }

    [DataContract]
    public class ExpReportWithExpenses : ExpReport
    {
        public ExpReportWithExpenses()
        {
            Expenses = new List<ExpReportDet>();
            //Expense = new List<Expense>();
            //ExpensesId = new List<int>();
        }

        public ExpReportWithExpenses(ExpReport expReport)
        {
            Id = expReport.Id;
            IdCompany = expReport.IdCompany;
            IdPolicy = expReport.IdPolicy;
            IdFund = expReport.IdFund;
            IdBPartner = expReport.IdBPartner;
            IdRequestUser = expReport.IdRequestUser;
            Type = expReport.Type;
            Title = expReport.Title;
            ReportNbr = expReport.ReportNbr;
            Comments = expReport.Comments;
            Status = expReport.Status;
            SendDate = expReport.SendDate;
            CloseDate = expReport.CloseDate;
            ReportTotal = expReport.ReportTotal;
            RepTtlApprvd = expReport.RepTtlApprvd;
            Currency = expReport.Currency;
            AccountCode = expReport.AccountCode;
            TransDate = expReport.TransDate;
            TransCurr = expReport.TransCurr;
            TransRate = expReport.TransRate;
            PaymentMethod = expReport.PaymentMethod;
            OperationCode = expReport.OperationCode;
            TransAmnt = expReport.TransAmnt;
            FCTransAmnt = expReport.FCTransAmnt;
            Comment = expReport.Comment;
            IsIntegrated = expReport.IsIntegrated;
            IntegrationDate = expReport.IntegrationDate;
            IntegrationCode = expReport.IntegrationCode;
            IntegrationType = expReport.IntegrationType;
            PaymentDocEntry = expReport.PaymentDocEntry;
            CreatedAt = expReport.CreatedAt;
            UpdateAt = expReport.UpdateAt;
            IdCreaUser = expReport.IdCreaUser;
            IdUpdUser = expReport.IdUpdUser;
            IsDeleted = expReport.IsDeleted;

            OrderCode = expReport.OrderCode;
            OrderName = expReport.OrderName;

            //Expense = new List<Expense>();
        }

        //[DataMember]
        //public List<Expense> Expense { get; set; }
        [DataMember]
        public List<ExpReportDet> Expenses { get; set; }
    }

    public class ExpReportDet
    {
        /// <summary>
        /// Id del gasto
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Id de usuario que actualiza el registro
        /// </summary>
        public int? IdUpdUser { get; set; }
    }

    //[DataContract]
    //public class ExpReportWithExpenses
    //{
    //    public ExpReportWithExpenses()
    //    {
    //        Expense = new List<Expense>();
    //    }

    //    [DataMember]
    //    public ExpReport ExpReport { get; set; }

    //    [DataMember]
    //    public List<Expense> Expense { get; set; }
    //}
}
