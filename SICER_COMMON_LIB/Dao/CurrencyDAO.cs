using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;

namespace SICER.COMMON.Dao
{
    public static class CurrencyDAO
    {
        public static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bCurrencyMethodEnum method, out string requestMethod)
        {
            baseAddress = bCurrency.GetUriBaseAddress();
            t = bCurrency.GetMethodTemplate(method, out requestMethod);
        }

        public static Currency GetCurrencyById(int iId, bool bValidateNullResponse = false)
        {
            Currency currency;

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bCurrencyMethodEnum.GetCurrency, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("id", iId.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            currency = JsonConvert.DeserializeObject<Currency>(tramaJson);

            return currency;
        }

        public static Currency GetMainCurrency(int idCompany)
        {
            List<Currency> currencies = GetCurrenciesByIdCompany(idCompany);

            return (from c in currencies where c.IsMainCurr & !c.IsDeleted select c).FirstOrDefault();
        }

        public static List<Currency> GetCurrenciesByIdCompany(int idCompany, bool bValidateNullOrEmptyResponse = false)
        {
            List<Currency> currencies;

            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bCurrencyMethodEnum.GetCurrencies, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idCompany", idCompany.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            currencies = JsonConvert.DeserializeObject<List<Currency>>(tramaJson);

            if (bValidateNullOrEmptyResponse && (currencies == null || currencies.Count == 0))
            {
                throw new Exception($"La compañia con Id N° {idCompany} no posee monedas asignadas (IdCompany).");
            }

            return currencies;
        }
    }
}
