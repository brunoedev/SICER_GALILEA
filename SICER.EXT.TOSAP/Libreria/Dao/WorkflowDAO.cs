using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.Helpers;
using System.Collections.Generic;
using System.Configuration;

namespace SICER.EXT.TOSAP.Libreria.Dao
{
    public static class WorkflowDAO
    {

        public static List<Workflow> GetWorkflowByIdPolicy(int idPolicy)
        {

            List<Workflow> workflow = new List<Workflow>();


            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            try
            {
                var response = new HttpClientApiResult<Workflow, object>()
                   .ResponseDataGet($"{uriBase}/api/Workflow/Search?IdPolicy={idPolicy}");

                if (response.IsValid)
                {
                    workflow.AddRange(response.EntityList);
                }
            }
            catch (System.Exception ex) { }


            return workflow;

            //List<Workflow> bWorkflowlist = null; ;
            ////
            //Uri baseAddress, candidate;
            //UriTemplate t;
            //UriTemplateMatch tm;
            //HttpWebRequest request;
            //HttpWebResponse response;
            //StreamReader reader;
            //string requestMethod, tramaJson;
            //NameValueCollection vals;

            //GetUriTemp(out baseAddress, out t, bWorkflowMethodEnum.GetWorkflows, out requestMethod);
            //vals = new NameValueCollection();
            //vals.Add("idPolicy", idPolicy.ToString());

            //candidate = t.BindByName(baseAddress, vals);
            //tm = t.Match(baseAddress, candidate);

            //request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            //request.Method = requestMethod;

            //response = (HttpWebResponse)request.GetResponse();
            //reader = new StreamReader(response.GetResponseStream());
            //tramaJson = reader.ReadToEnd();
            //reader.Dispose();

            //bWorkflowlist = JsonConvert.DeserializeObject<List<Workflow>>(tramaJson);

            //if (bWorkflowlist == null) bWorkflowlist = new List<Workflow>();

            //return bWorkflowlist;
        }
    }
}
