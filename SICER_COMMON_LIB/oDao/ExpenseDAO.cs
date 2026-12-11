using Newtonsoft.Json.Linq;
using SICER.COMMON.Domains;
using SICER.COMMON.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace SICER.COMMON.oDao
{
    public static class ExpenseDAO
    {
        static readonly string _url = $"{Properties.Resources.BSL_oData_UriBaseAddress}/Expenses";

        public static List<Expense> GetExpensesById(List<int> expensesId, string columns = "")
        {
            if (string.IsNullOrEmpty(columns)) columns = "*";
            StringBuilder filterQuery = new StringBuilder();
            int lastIndex = expensesId.Count - 1;
            for (int i = 0; i <= lastIndex; i++)
            {
                filterQuery.Append($" Id eq {expensesId[i]} ");
                if (i != lastIndex)
                {
                    filterQuery.Append(" or ");
                }
            }

            var url = $"{_url}/?$select={columns}&$filter={filterQuery}";
            var root = JObject.Parse(ApiHelper.Get(url));
            return root["value"].ToObject<List<Expense>>();
            //var data = (string)result["value"][0]["U_MSS_MNPC"];

            //return (List<Expense>)ApiHelper.Get(url, typeof(ODataResponse<List<Expense>>));
        }

    }
}
