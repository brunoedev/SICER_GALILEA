using SICER.COMMON.Enums.UriColl;
using System;


namespace SICER.COMMON.UriColl.BSL
{
    public static class bWorkflow
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}WorkflowService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bWorkflowMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bWorkflowMethodEnum.GetWorkflows:
                    t = new UriTemplate("Workflow/List/?id={id}&approverId={approverId}&idPolicy={idPolicy}&level={level}");
                    requestMethod = "GET";
                    break;
                case bWorkflowMethodEnum.CreateWorkflow:
                    t = new UriTemplate("Workflow");
                    requestMethod = "POST";
                    break;
                case bWorkflowMethodEnum.UpdateWorkflow:
                    t = new UriTemplate("Workflow");
                    requestMethod = "PUT";
                    break;
                case bWorkflowMethodEnum.DeleteWorkflow:
                    t = new UriTemplate("Workflow");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
