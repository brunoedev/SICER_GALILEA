//using SICER.COMMON.Dao;
using SICER.EXT.TOSCR.Libreria.Dao;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.DIAPI;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Dao;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Domains;
using SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception;
//using SICER.COMMON.SAP.XSEngine.Domains;
//using SICER.COMMON.SAP.XSEngine.Exception;
//using SICER.COMMON.SAP.XSEngine.XsMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace SICER.EXT.TOSCR.Herramientas
{
    public class Useful
    {
        public static decimal ConvertToForeignCurr(decimal? v, decimal? transRate, int NumberDecimal)
        {
            return decimal.Round((v.GetValueOrDefault(0) / transRate.GetValueOrDefault(1)), NumberDecimal);
        }

        public static decimal ConvertToLocalCurr(decimal? v, decimal? transRate, int NumberDecimal)
        {
            return decimal.Round(v.GetValueOrDefault(0) * transRate.GetValueOrDefault(1), NumberDecimal);
        }

        public static decimal GetCurrencyRate(ServiceLayerConnection cnn, string currCode, DateTime transDate)
        {
            decimal dRate = 1;
            var obj = new CurrencyRate()
            {
                Currency = currCode,
                Date = transDate.ToString("yyyyMMdd")
            };
            var iResponse = new CurrencyRateDAO(cnn).GetCurrencyRate(obj);
            if (iResponse.StatusCode != HttpStatusCode.OK && iResponse.StatusCode != HttpStatusCode.Created)
            {
                throw new Exception(
                    $"[ServiceLayer.Exception] (GetCurrencyRate) Message: {new ExceptionHandler(iResponse.Content).ErrorMessage}");
            }

            if (!decimal.TryParse(iResponse.Content, out dRate))
            {
                throw new Exception("[ServiceLayer.Exception] (GetCurrencyRate) Message: No se ha podido obtener el tipo de cambio.");
            }

            return dRate;
        }

        public static decimal GetCurrencyRate(DIAPIConnection cnn, string currCode, DateTime transDate)
        {
            SAPbobsCOM.Recordset oRecordSet = null;
            decimal dRate = 1;

            oRecordSet = (SAPbobsCOM.Recordset)cnn.oCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(QueryExchangeRate(cnn.oCompany.DbServerType, currCode, transDate.ToString("yyyyMMdd")));

            if (oRecordSet.RecordCount == 0)
            {
                throw new Exception("[DIAPI.Exception] (GetCurrencyRate) Message: No se ha podido obtener el tipo de cambio.");
            }
            else
            {
                while (!oRecordSet.EoF)
                {
                    dRate = decimal.Parse(oRecordSet.Fields.Item("Rate").Value.ToString());
                    oRecordSet.MoveNext();
                }
            }
            return dRate;
        }

        //public static decimal GetCurrencyRate(string dataBase, string isoCurr, DateTime transDate)
        //{
        //    var dao = new CurrencyXS();
        //    var iResponse = dao.GetRate(dataBase, isoCurr, transDate.ToString("yyyyMMdd"));
        //    if (iResponse.StatusCode != HttpStatusCode.OK)
        //    {
        //        throw new Exception("[XSEngine.Exception] (GetRate) Message: " + new XsExceptionHandler(iResponse.Content).ErrorMessage);
        //    }

        //    var result = JsonConvert.DeserializeObject<GetRateResult>(iResponse.Content);

        //    if (result == null || result.data == null || result.data.Count == 0 || !decimal.TryParse((from g in result.data select g.Rate).FirstOrDefault(), out decimal dRate))
        //    {
        //        throw new Exception("[XSEngine.Exception] (GetRate) Message: No se ha podido obtener el tipo de cambio.");
        //    }

        //    return dRate;
        //}

        private static string QueryExchangeRate(SAPbobsCOM.BoDataServerTypes bo_ServerTypesEnum, string currCode, string sFecha)
        {
            StringBuilder m_sSQL = new StringBuilder();
            m_sSQL.Length = 0;
            switch (bo_ServerTypesEnum)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    m_sSQL.AppendFormat("SELECT * FROM ORTT WHERE \"Currency\" = '{0}' AND CAST(\"RateDate\" AS DATE) = CAST('{1}' AS DATE) ", currCode, sFecha);
                    break;
                default:
                    m_sSQL.AppendFormat("SELECT * FROM ORTT WHERE Currency = '{0}' AND CAST(RateDate AS DATE) = CAST('{1}' AS DATE) ", currCode, sFecha);
                    break;
            }
            return m_sSQL.ToString();
        }

        public static void GetMainCurrencyCompany(Company company, out Currency mainCurr)
        {
            mainCurr = CurrencyDAO.GetMainCurrency(company.Id);
            if (mainCurr == null)
            {
                throw new Exception(
                    $"[Common.Exception] Message: No se ha especificado la moneda principal de la compañía '{company.CompanyName}'. Operación cancelada.");
            }
        }

        public static Currency GetCompanyMainCurr(int idCompany, Company company = null)
        {
            List<Currency> currencies = new List<Currency>();

            currencies = (company ?? CompanyDAO.GetCompanyById(idCompany, true)).Currency;
            if (currencies == null)
            {
                currencies = CurrencyDAO.GetCurrenciesByIdCompany(idCompany, true);
            }

            var currency = (from c in currencies
                            where c.IsMainCurr == true && c.IsDeleted == false
                            select c).FirstOrDefault();

            if (currency == null)
            {
                throw new Exception("La companía no tiene una moneda principal especificada.");
            }

            return currency;
        }

        public int GetFolioNumFromString(string code)
        {
            if (!string.IsNullOrEmpty(code) && code.Length >= 11)
            {
                if (int.TryParse(code.Substring(5, code.Length - 5), out int folioNum))
                {
                    return folioNum;
                }
                else return 0;
            }
            else
                return 0;
        }

        public string GetFolioPrefFromString(string code)
        {

            if (!string.IsNullOrEmpty(code) && code.Length >= 4)
            {
                return code.Substring(0, 4);
            }
            else
                return null;
        }
    }
}
