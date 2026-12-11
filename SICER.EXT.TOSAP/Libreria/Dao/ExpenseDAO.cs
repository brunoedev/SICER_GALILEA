using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.DTOs;
using SICER.EXT.TOSAP.Libreria.Exception;
using SICER.EXT.TOSAP.Libreria.Helpers;
using SICER.EXT.TOSAP.Libreria.Models;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.ServiceModel.Web;

namespace SICER.EXT.TOSAP.Libreria.Dao
{
    public static class ExpenseDAO
    {

        public static Expense GetExpenseById(int id, bool bValidateNullResponse = false)
        {

            Expense expense = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<Expense, object>()
                    .ResponseDataGet($"{uriBase}/api/Expense/{id}");

                if (response.IsValid)
                {
                    expense = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (bValidateNullResponse && expense == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(Expense)} con ID N° {id} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(Expense)} con ID N° {id} no ha sido identificado.");
            }

            return expense;
        }

        public static List<Expense> GetExpenses(string idCompany = "", string idPolicy = "", string idExpReport = "", string idFundRefund = "", string idBPartner = ""
            , string idUser = "", string docType = "", string docSubType = "", string status = "", string dateFrom = "", string dateTo = "")
        {

            List<Expense> expense = new List<Expense>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var mParams = new List<ParamModel>();
                mParams.Add(new ParamModel("IdCompany", idCompany.ToString()));
                if (!string.IsNullOrEmpty(idUser)) mParams.Add(new ParamModel("IdUser", idUser));
                //if (!string.IsNullOrEmpty(idPolicy)) mParams.Add(new ParamModel("IdPolicy", idPolicy));
                if (!string.IsNullOrEmpty(idExpReport)) mParams.Add(new ParamModel("IdExpReport", idExpReport));
                if (!string.IsNullOrEmpty(idFundRefund)) mParams.Add(new ParamModel("IdFundRefund", idFundRefund));
                if (!string.IsNullOrEmpty(idBPartner)) mParams.Add(new ParamModel("IdBPartner", idBPartner));
                //if (!string.IsNullOrEmpty(docType)) mParams.Add(new ParamModel("DocType", docType));
                //if (!string.IsNullOrEmpty(docSubType)) mParams.Add(new ParamModel("DocSubType", docSubType));
                if (!string.IsNullOrEmpty(status)) mParams.Add(new ParamModel("Status", status));
                //if (!string.IsNullOrEmpty(dateFrom)) mParams.Add(new ParamModel("DateFrom", dateFrom));
                //if (!string.IsNullOrEmpty(dateTo)) mParams.Add(new ParamModel("DateTo", dateTo));

                //var response = new HttpClientApiResult<Expense, object>()
                //   .ResponseDataGet($"{uriBase}/api/Expense/ExpensesInfo?IdCompany={idCompany}&IdCreaUser={idUser}&SearchValue=Null" +
                //   $"&IdPolicy={idPolicy}&IdExpReport={idExpReport}&IdFundRefund={idFundRefund}&IdBPartner={idBPartner}&DocType={docType}" +
                //   $"&DocSubType={docSubType}&Status={status}&DateFrom={dateFrom}&DateTo={dateTo}");

                var response = new HttpClientApiResult<Expense, object>()
                   .ResponseDataGet($"{uriBase}/api/Expense/Search", mParams);

                if (response.IsValid)
                {
                    expense.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            return expense;
        }

        public static List<Expense> GetExpensesById(List<int> expensesId)
        {
            List<Expense> expense = new List<Expense>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<Expense, object>()
                   .ResponseDataGet($"{uriBase}/api/Expense/ExpensesByIdList/{expensesId}");

                if (response.IsValid)
                {
                    expense.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            return expense;
        }

        public static ResponseModel<ResponseDTO> CreateExpense(Expense expense)
        {
            ResponseModel<ResponseDTO> result;

            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, Expense>()
                                        .ResponseDataPost($"{uriBase}/api/Expense", expense);

            if ((result?.IsValid ?? false) == false)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = !string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                //        result.auditResponse?.responseMessage :
                //        "No se pudo establecer conexión con el servidor");
            }

            return result;
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.CreateExpense, out requestMethod);

            //candidate = new Uri($"{baseAddress}expense");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(expense);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //return JsonConvert.DeserializeObject<Expense>(tramaJson);
        }

        public static ResponseModel<ResponseDTO> UpdateExpense(Expense expense)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, Expense>()
                .ResponseDataPut($"{uriBase}/api/Expense", expense);

            if ((result?.IsValid ?? false) == false)
            {

                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return result;
        }

        public static ResponseModel<ResponseDTO> UpdateExpense2(Expense expense)
        {

            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            result = new HttpClientApiResult<ResponseDTO, Expense>()
                .ResponseDataPut($"{uriBase}/api/Expense/UpdateExpense2", expense);

            if ((result?.IsValid ?? false) == false)
            {

                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return result;
        }

        public static void DeleteExpense(Expense expense)
        {
            ResponseModel<ResponseDTO> result;
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

            var delExpense = new DeleteModel()
            {
                id = expense.Id,
                idUpdUser = expense.IdUpdUser
            };

            result = new HttpClientApiResult<ResponseDTO, object>()
                .ResponseDataDelete($"{uriBase}/api/Expense", delExpense);

            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //string requestMethod;
            //GetUriTemp(out baseAddress, out t, bExpenseMethodEnum.DeleteExpense, out requestMethod);

            //candidate = new Uri($"{baseAddress}expense");
            //tm = t.Match(baseAddress, candidate);

            //string postData = new JavaScriptSerializer().Serialize(expense);
            //byte[] data = Encoding.UTF8.GetBytes(postData);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;
            //request.Headers.Set("Pragma", "no-cache");
            //request.ContentLength = data.Length;
            //request.ContentType = "application/json";
            //request.GetRequestStream().Write(data, 0, data.Length);
            //request.GetResponse();
        }

        public static List<Expense> GetExpensesByIdExpReport(int idExpReport/*, int? Status*/)
        {

            List<Expense> expenses = new List<Expense>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<Expense, object>()
                   .ResponseDataGet($"{uriBase}/api/Expense/Search?IdExpReport={idExpReport}");

                if (response.IsValid)
                {
                    expenses.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }

            if (expenses == null) expenses = new List<Expense>();

            return expenses;
        }

        public static List<Expense> GetPendentsExpenseToSAP(int idCompany, int IdExpReport)
        {
            List<Expense> result = new List<Expense>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<Expense, object>()
                   .ResponseDataGet($"{uriBase}/api/Expense/PendingExpenseToSap?IdCompany={idCompany}&IdExpReport={IdExpReport}");

                if (response.IsValid)
                {
                    if (response.Entity != null)
                    {
                        result.Add(response.Entity);
                    }
                    else
                    {
                        result.AddRange(response.EntityList);
                    }
                }
            }
            catch (System.Exception ex) { }

            if (result == null) result = new List<Expense>();

            return result;
        }

        public static List<Expense> GetCanceledExpensesToSAP(int idCompany)
        {
            List<Expense> result = new List<Expense>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<Expense, object>()
                   .ResponseDataGet($"{uriBase}/api/Expense/CanceledExpenses?IdCompany={idCompany}");

                if (response.IsValid)
                {
                    result.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }

            if (result == null) result = new List<Expense>();

            return result;
        }
    }
}
