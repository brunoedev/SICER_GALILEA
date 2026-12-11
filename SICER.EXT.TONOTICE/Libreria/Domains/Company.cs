using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TONOTICE.Libreria.Domains
{
    [DataContract]
    public class Company_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string CompanyCod { get; set; }
        [DataMember]
        public string CompanyName { get; set; }
        [DataMember]
        public string CompanyAddres { get; set; }
        [DataMember]
        public string Country { get; set; }
        [DataMember]
        public string Phone1 { get; set; }
        [DataMember]
        public string Phone2 { get; set; }
        [DataMember]
        public string E_mail { get; set; }
        [DataMember]
        public string MainCurrency { get; set; }
        [DataMember]
        public int NumberDecimal { get; set; }
        [DataMember]
        public bool ActTpFundMaint { get; set; }
        [DataMember]
        public bool ActTpFundTransf { get; set; }
        [DataMember]
        public bool ActTpFundReturn { get; set; }
        [DataMember]
        public bool ActProvFundReq { get; set; }
        [DataMember]
        public bool ActTpExpense { get; set; }
        [DataMember]
        public bool ActPaymntAssess { get; set; }
        [DataMember]
        public bool ActElectReceivers { get; set; }
        [DataMember]
        public string SmtpHost { get; set; }
        [DataMember]
        public int SmtpPort { get; set; }
        [DataMember]
        public string MailClientFrom { get; set; }
        [DataMember]
        public string MailClientPassw { get; set; }
        [DataMember]
        public string SAPdbName { get; set; }
        [DataMember]
        public string SAPdbUser { get; set; }
        [DataMember]
        public string SAPdbPassw { get; set; }
        [DataMember]
        public int DBType { get; set; }
        [DataMember]
        public string NDBHanaServer { get; set; }
        [DataMember]
        public string SAPdbServer { get; set; }
        [DataMember]
        public string SAPLicenseServer { get; set; }
        [DataMember]
        public string SAPuserDB { get; set; }
        [DataMember]
        public string SAPpassDB { get; set; }
        [DataMember]
        public string FTPsvrIP { get; set; }
        [DataMember]
        public Nullable<int> FTPsvrPort { get; set; }
        [DataMember]
        public string FTPsvrUser { get; set; }
        [DataMember]
        public string FTPsvrPassw { get; set; }
        [DataMember]
        public bool IsFTPsvr { get; set; }
        [DataMember]
        public string AttachLocation { get; set; }
        [DataMember]
        public string CompanyLogo { get; set; }
        [DataMember]
        public string TransacCode1 { get; set; }
        [DataMember]
        public string TransacCode2 { get; set; }
        [DataMember]
        public string TransacCode3 { get; set; }
        [DataMember]
        public string TransacCode4 { get; set; }

        [DataMember]
        public string DefTaxCode { get; set; }
        [DataMember]
        public string DefTaxCode1 { get; set; }
        [DataMember]
        public string DefTaxCode2 { get; set; }

        [DataMember]
        public Nullable<int> DefDocSeries1 { get; set; }
        [DataMember]
        public Nullable<int> DefDocSeries2 { get; set; }
        [DataMember]
        public Nullable<int> DefDocSeries3 { get; set; }
        [DataMember]
        public Nullable<int> DefDocSeries4 { get; set; }

        [DataMember]
        public string DefTempAccount { get; set; }
        [DataMember]
        public string DefAccount1 { get; set; }
        [DataMember]
        public string DefAccount2 { get; set; }
        [DataMember]
        public string DefAccount3 { get; set; }
        [DataMember]
        public string DefAccount4 { get; set; }
        [DataMember]
        public string DefAccount5 { get; set; }
        [DataMember]
        public string DefAccount6 { get; set; }
        [DataMember]
        public string DefAccount7 { get; set; }
        [DataMember]
        public string DefAccount8 { get; set; }
        [DataMember]
        public string DefAccount9 { get; set; }
        [DataMember]
        public string DefAccount10 { get; set; }
        [DataMember]
        public string DefAccount11 { get; set; }
        [DataMember]
        public string DefAccount12 { get; set; }
        [DataMember]
        public string DocTypeCodeRH { get; set; }
        [DataMember]
        public bool IsMSSLocalization { get; set; }
        [DataMember]
        public bool IsWithholdAgent { get; set; }
        [DataMember]
        public bool ActPurchProration { get; set; }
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
        
        //Mejora Impuesto Bolsa Plástica inicio
        [DataMember]
        public string DefAccount13 { get; set; }
        [DataMember]
        public string DefAccount14 { get; set; }
        [DataMember]
        public string DefTaxCodeICBPER { get; set; }
        [DataMember]
        public string DefTaxCodePlasticBag { get; set; }
        //Mejora Impuesto Bolsa Plástica final
        [DataMember]
        public bool IsAccDateLocked { get; set; }
    }


    [DataContract]
    public class Company : Company_Base
    {
        //[DataMember]
        //public List<Account> Account { get; set; }
        //[DataMember]
        //public List<BPartner> BPartner { get; set; }
        ////[DataMember]
        ////public User User { get; set; }
        //[DataMember]
        //public List<CostCenter> CostCenter { get; set; }
        //[DataMember]
        //public List<Currency> Currency { get; set; }
        //[DataMember]
        //public List<Expense> Expense { get; set; }
        //[DataMember]
        //public List<ExpReport> ExpReport { get; set; }
        //[DataMember]
        //public List<File> File { get; set; }
        [DataMember]
        public List<Fund> Fund { get; set; }
        //[DataMember]
        //public List<FundRefund> FundRefund { get; set; }
        //[DataMember]
        //public List<FundRequest> FundRequest { get; set; }
        //[DataMember]
        //public List<FundTransac> FundTransac { get; set; }
        //[DataMember]
        //public List<Policy> Policy { get; set; }
        //[DataMember]
        //public List<TpFund> TpFund { get; set; }
        //[DataMember]
        //public List<UserRolPerm> UserRolPerm { get; set; }

    }
}
