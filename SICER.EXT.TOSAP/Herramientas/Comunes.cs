using SICER.COMMON.Dao;
using SICER.COMMON.Domains;
using SICER.COMMON.SAP.DIAPI;
using SICER.COMMON.SAP.ServiceLayer.Dao;
using SICER.COMMON.SAP.ServiceLayer.Domains;
using SICER.COMMON.SAP.ServiceLayer.Exception;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TOSAP.Herramientas
{
    class Comunes
    {
        internal decimal ConvertToForeignCurr(decimal? v, decimal? transRate)
        {
            return decimal.Round((v.GetValueOrDefault(0) / transRate.GetValueOrDefault(1)), 2);
        }

        internal decimal ConvertToLocalCurr(decimal? v, decimal? transRate)
        {
            return decimal.Round(v.GetValueOrDefault(0) * transRate.GetValueOrDefault(1), 2);
        }

        internal decimal GetCurrencyRate(ServiceLayerConnection cnn, string currCode, DateTime transDate)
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
                throw new Exception("[ServiceLayer.Exception] (GetCurrencyRate) Message: " + new ExceptionHandler(iResponse.Content).ErrorMessage);
            }

            if (!decimal.TryParse(iResponse.Content, out dRate))
            {
                throw new Exception("[ServiceLayer.Exception] (GetCurrencyRate) Message: No se ha podido obtener el tipo de cambio.");
            }

            return dRate;
        }


        internal decimal GetCurrencyRate(DIAPIConnection cnn, string currCode, DateTime transDate)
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

        private string QueryExchangeRate(SAPbobsCOM.BoDataServerTypes bo_ServerTypesEnum, string currCode, string sFecha)
        {
            StringBuilder m_sSQL = new StringBuilder();
            m_sSQL.Length = 0;
            switch (bo_ServerTypesEnum)
            {
                case SAPbobsCOM.BoDataServerTypes.dst_HANADB:
                    m_sSQL.AppendFormat("SELECT * FROM ORTT WHERE \"Currency\" = '{0}' AND CAST(\"RateDate\" AS DATE) = CAST('{1}' AS DATE) ", currCode, sFecha );
                    break;
                default:
                    m_sSQL.AppendFormat("SELECT * FROM ORTT WHERE Currency = '{0}' AND CAST(RateDate AS DATE) = CAST('{1}' AS DATE) ", currCode, sFecha);
                    break;
            }
            return m_sSQL.ToString();
        }

        internal void GetMainCurrencyCompany(Company company, out Currency mainCurr)
        {
            mainCurr = CurrencyDAO.GetMainCurrency(company.Id);
            if (mainCurr == null)
            {
                throw new Exception("[Common.Exception] Message: No se ha especificado la moneda principal de la compañía '" + company.CompanyName + "'" +
                    ". Operación cancelada.");               
            }
        }
    }
}
