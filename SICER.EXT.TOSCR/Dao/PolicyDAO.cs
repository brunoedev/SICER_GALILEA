using MSS_SICER.APLICACION.Helper;
using MSS_SICER.APLICACION.Modelo;
using Newtonsoft.Json;
using RestSharp;
using SICER.COMMON.Domains;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TOSCR.Dao
{
    public class PolicyDAO
    {

        public static Policy findPolicy(int idcompany,string tipo, string cuenta,string moneda)
        {
            var res = new List<Policy>();
            try
            {
                var uriBase = bPolicy.GetUriBaseAddress();
                var lstParams = new List<ParamModel>();
                lstParams.Add(new ParamModel("idcompany", idcompany.ToString()));
                lstParams.Add(new ParamModel("type", tipo.ToString()));
               
                var restResponse = RestCall.makeRequest(uriBase.AbsoluteUri + "Policy/List", Method.GET, lstParams);
                if (restResponse.StatusCode == HttpStatusCode.OK) { }
                res = JsonConvert.DeserializeObject<List<Policy>>(restResponse.Content);
                //res = lista.FirstOrDefault(x => x.Id == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine("" + ex.Message );

                

            }

            return res.Where(x => x.AcctCode ==cuenta && x.Currency==moneda && x.IsTpFundPolicy==true).FirstOrDefault();
        }
    }
}
