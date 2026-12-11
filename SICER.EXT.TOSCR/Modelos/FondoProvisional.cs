using System;
using System.Collections.Generic;

namespace SICER.EXT.TOSCR.Modelo
{
    public class FondoProvisional
    {
        public FondoProvisional()
        {
            PaymentInvoices = new List<InvoicePayment>();
        }

        public int DocEntry { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string DocCurrency { get; set; }
        public decimal CashSum { get; set; }

        public string U_MSS_CDOS { get; set; }
        public string U_MSS_ABOR { get; set; }

        public decimal TransferSum { get; set; }
        public string BankAccount { get; set; }
        public DateTime TaxDate { get; set; }
        public string JournalRemarks { get; set; }
        public string U_MSS_CDPL { get; set; }
        public string U_MSS_FCPL { get; set; }

        public string TransferReference { get; set; }

        public string TransferAccount { get; set; }

        public string ControlAccount { get; set; }

        public decimal DocRate { get; set; }

        public List<InvoicePayment> PaymentInvoices { get; set; }

    }

    public class InvoicePayment
    {
        public int LineNum { get; set; }
        public int DocEntry { get; set; }
        public decimal SumApplied { get; set; }
        public decimal AppliedFC { get; set; }
    }
}
