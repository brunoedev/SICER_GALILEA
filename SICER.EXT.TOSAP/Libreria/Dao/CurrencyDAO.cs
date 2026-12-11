using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.Exception;
using SICER.EXT.TOSAP.Libreria.Helpers;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.ServiceModel.Web;

namespace SICER.EXT.TOSAP.Libreria.Dao
{
    public static class CurrencyDAO
    {

        public static Currency GetCurrencyById(int iId, bool bValidateNullResponse = false)
        {
            Currency currency = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<Currency, object>()
                    .ResponseDataGet($"{uriBase}/api/Currency/{iId}");

                if (response.IsValid)
                {
                    currency = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (bValidateNullResponse && currency == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(Currency)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(Currency)} con ID N° {iId} no ha sido identificado.");
            }
            return currency;
        }

        public static Currency GetMainCurrency(int idCompany)
        {
            List<Currency> currencies = GetCurrenciesByIdCompany(idCompany);

            return (from c in currencies where c.IsMainCurr & !c.IsDeleted select c).FirstOrDefault();
        }

        public static List<Currency> GetCurrenciesByIdCompany(int idCompany, bool bValidateNullOrEmptyResponse = false)
        {
            List<Currency> currencies = new List<Currency>();

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<Currency, object>()
                   .ResponseDataGet($"{uriBase}/api/Currency/Search?IdCompany={idCompany}");

                if (response.IsValid)
                {
                    currencies.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            if (bValidateNullOrEmptyResponse && (currencies == null || currencies.Count == 0))
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"La compañia con Id N° {idCompany} no posee monedas asignadas (IdCompany).",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"La compañia con Id N° {idCompany} no posee monedas asignadas (IdCompany).");
            }

            return currencies;
        }
    }
}
