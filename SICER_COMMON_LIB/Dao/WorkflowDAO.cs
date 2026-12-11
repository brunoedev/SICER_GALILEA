using Newtonsoft.Json;
using SICER.COMMON.Domains;
using SICER.COMMON.Enums.UriColl;
using SICER.COMMON.UriColl.BSL;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace SICER.COMMON.Dao
{
    public static class WorkflowDAO
    {
        private static void GetUriTemp(out Uri baseAddress, out UriTemplate t, bWorkflowMethodEnum method, out string requestMethod)
        {

            baseAddress = bWorkflow.GetUriBaseAddress();
            t = bWorkflow.GetMethodTemplate(method, out requestMethod);
        }

        public static List<Workflow> GetWorkflowByIdPolicy(int idPolicy)
        {
            List<Workflow> bWorkflowlist = null; ;
            //
            Uri baseAddress, candidate;
            UriTemplate t;
            UriTemplateMatch tm;
            HttpWebRequest request;
            HttpWebResponse response;
            StreamReader reader;
            string requestMethod, tramaJson;
            NameValueCollection vals;

            GetUriTemp(out baseAddress, out t, bWorkflowMethodEnum.GetWorkflows, out requestMethod);
            vals = new NameValueCollection();
            vals.Add("idPolicy", idPolicy.ToString());

            candidate = t.BindByName(baseAddress, vals);
            tm = t.Match(baseAddress, candidate);

            request = (HttpWebRequest)WebRequest.Create(tm.RequestUri);
            request.Method = requestMethod;

            response = (HttpWebResponse)request.GetResponse();
            reader = new StreamReader(response.GetResponseStream());
            tramaJson = reader.ReadToEnd();
            reader.Dispose();

            bWorkflowlist = JsonConvert.DeserializeObject<List<Workflow>>(tramaJson);

            if (bWorkflowlist == null) bWorkflowlist = new List<Workflow>();

            return bWorkflowlist;
        }
    }
}
