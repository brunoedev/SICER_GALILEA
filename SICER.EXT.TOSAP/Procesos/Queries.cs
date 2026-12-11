using SAPbobsCOM;
using System;
using System.Text;

namespace SICER.EXT.TOSAP.Procesos
{
    public static class Queries
    {
        internal static string GetSearchPurchaseInvoiceQuery(SAPbobsCOM.BoDataServerTypes boDataServerTypes, string cardCode, string folioPref, string folioNum)
        {
            StringBuilder stringBuilder = new StringBuilder();
            switch (boDataServerTypes)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    stringBuilder.Append("SELECT * FROM ( ");

                    stringBuilder.Append("SELECT \"DocEntry\", \"FolioPref\", \"FolioNum\", \"CardCode\", 'N' AS \"IsDraf\" FROM OPCH ");
                    stringBuilder.AppendFormat("WHERE IFNULL(\"FolioPref\", '') = '{0}' ", folioPref);
                    stringBuilder.AppendFormat("AND IFNULL(\"FolioNum\", 0) = {0} ", folioNum);

                    stringBuilder.Append("UNION ALL ");

                    stringBuilder.Append("SELECT \"DocEntry\", \"FolioPref\", \"FolioNum\", \"CardCode\", 'Y' AS \"IsDraf\" FROM ODRF ");
                    stringBuilder.Append("WHERE \"ObjType\" = 18 ");
                    stringBuilder.AppendFormat("AND IFNULL(\"FolioPref\", '') = '{0}' ", folioPref);
                    stringBuilder.AppendFormat("AND IFNULL(\"FolioNum\", 0) = {0} ", folioNum);

                    stringBuilder.Append(") AS Source ");

                    stringBuilder.Append("GROUP BY \"DocEntry\",\"FolioPref\", \"FolioNum\", \"CardCode\", \"IsDraf\" ");
                    break;
                default:
                    stringBuilder.Append("SELECT * FROM ( ");

                    stringBuilder.Append("SELECT DocEntry, FolioPref, FolioNum, CardCode, 'N' AS 'IsDraf' FROM OPCH ");
                    stringBuilder.AppendFormat("WHERE ISNULL(FolioPref, '') = '{0}' ", folioPref);
                    stringBuilder.AppendFormat("AND ISNULL(FolioNum, 0) = {0} ", folioNum);

                    stringBuilder.Append("UNION ALL ");

                    stringBuilder.Append("SELECT DocEntry, FolioPref, FolioNum, CardCode, 'Y' AS 'IsDraf' FROM ODRF ");
                    stringBuilder.Append("WHERE ObjType = 18 ");
                    stringBuilder.AppendFormat("AND ISNULL(FolioPref, '') = '{0}' ", folioPref);
                    stringBuilder.AppendFormat("AND ISNULL(FolioNum, 0) = {0} ", folioNum);

                    stringBuilder.Append(") AS Source ");

                    stringBuilder.Append("GROUP BY DocEntry, FolioPref, FolioNum, CardCode, IsDraf ");

                    break;
            }
            return stringBuilder.ToString();
        }

        internal static string GetCompanyInfoQuery(SAPbobsCOM.BoDataServerTypes boDataServerTypes, string config)
        {
            StringBuilder stringBuilder = new StringBuilder();
            switch (boDataServerTypes)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    stringBuilder.AppendFormat("SELECT \"{0}\" FROM CINF", config);
                    break;
                default:
                    stringBuilder.AppendFormat("SELECT {0} FROM CINF", config);

                    break;
            }
            return stringBuilder.ToString();
        }

        internal static string GetOutgoingPaymentTransIdQuery(BoDataServerTypes boDataServerTypes, int docEntry)
        {
            StringBuilder stringBuilder = new StringBuilder();
            switch (boDataServerTypes)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    stringBuilder.AppendFormat("SELECT \"TransId\" FROM OVPM WHERE \"DocEntry\" = {0}", docEntry);
                    break;
                default:
                    stringBuilder.AppendFormat("SELECT TransId FROM OVPM WHERE DocEntry = {0}", docEntry);

                    break;
            }
            return stringBuilder.ToString();
        }

        internal static string GetIncomingPaymentTransIdQuery(BoDataServerTypes boDataServerTypes, int docEntry)
        {
            StringBuilder stringBuilder = new StringBuilder();
            switch (boDataServerTypes)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    stringBuilder.AppendFormat("SELECT \"TransId\" FROM ORCT WHERE \"DocEntry\" = {0}", docEntry);
                    break;
                default:
                    stringBuilder.AppendFormat("SELECT TransId FROM ORCT WHERE DocEntry = {0}", docEntry);

                    break;
            }
            return stringBuilder.ToString();
        }

        internal static string GetPayNoDocIncomingPaymentQuery(BoDataServerTypes boDataServerTypes, int docEntry)
        {
            StringBuilder stringBuilder = new StringBuilder();
            switch (boDataServerTypes)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    stringBuilder.AppendFormat("SELECT \"PayNoDoc\" FROM ORCT WHERE \"DocEntry\" = {0}", docEntry);
                    break;
                default:
                    stringBuilder.AppendFormat("SELECT PayNoDoc FROM ORCT WHERE DocEntry = {0}", docEntry);

                    break;
            }
            return stringBuilder.ToString();
        }

        internal static string GetPeriodStatQuery(BoDataServerTypes boDataServerTypes, DateTime date)
        {
            StringBuilder stringBuilder = new StringBuilder();
            string sDate;
            switch (boDataServerTypes)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    sDate = date.ToString("yyyy-MM-dd");
                    stringBuilder.Append("SELECT \"PeriodStat\" FROM OFPR ");
                    stringBuilder.AppendFormat("WHERE \"F_RefDate\" <= TO_DATE('{0}','YYYY-MM-DD') ", sDate);
                    stringBuilder.AppendFormat("AND \"T_RefDate\" >= TO_DATE('{0}','YYYY-MM-DD') ", sDate);
                    break;
                default:
                    sDate = date.ToString("dd/MM/yyyy");
                    stringBuilder.Append("SELECT PeriodStat FROM OFPR ");
                    stringBuilder.AppendFormat("WHERE F_RefDate <= CONVERT(DATETIME,'{0}',103) ", sDate);
                    stringBuilder.AppendFormat("AND T_RefDate >= CONVERT(DATETIME,'{0}',103) ", sDate);
                    break;
            }
            return stringBuilder.ToString();
        }

        internal static string GetLineIdAndTotalJournalEntry(BoDataServerTypes boDataServerTypes, string shortName, int transId)
        {
            StringBuilder stringBuilder = new StringBuilder();
            switch (boDataServerTypes)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    stringBuilder.AppendFormat("SELECT \"Line_ID\", \"Debit\", \"FCDebit\" FROM JDT1 WHERE \"TransId\" = {0} AND \"ShortName\" = '{1}' ", transId, shortName);
                    break;
                default:
                    stringBuilder.AppendFormat("SELECT Line_ID, Debit, FCDebit FROM JDT1 WHERE TransId = {0} AND ShortName = '{1}' ", transId, shortName);

                    break;
            }
            return stringBuilder.ToString();
        }
    }
}
