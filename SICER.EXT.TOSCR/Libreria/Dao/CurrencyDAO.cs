using Newtonsoft.Json;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.UriColl;
using SICER.EXT.TOSCR.Libreria.Exception;
using SICER.EXT.TOSCR.Libreria.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;


namespace SICER.EXT.TOSCR.Libreria.Dao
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
                
                throw new System.Exception($"El objeto {nameof(Currency)} con ID N° {iId} no ha sido identificado.");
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
            List<Currency> currencies= new List<Currency>();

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
                

                throw new System.Exception($"La compañia con Id N° {idCompany} no posee monedas asignadas (IdCompany).");
            }

            return currencies;
        }
    }
}
