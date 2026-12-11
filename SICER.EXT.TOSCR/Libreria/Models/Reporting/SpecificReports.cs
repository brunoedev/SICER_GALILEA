using System.Collections.Generic;

namespace SICER.EXT.TOSCR.Libreria.Models.Reporting
{
    public class SpecificReports
    {
        public int Index { get; set; }
        public string ReportName { get; set; }
        public string UriTemplate { get; set; }
        public List<ReportsParams> ReportsParams { get; set; }
    }

    public class ReportsParams
    {
        public int Index { get; set; }
        public int ParamType { get; set; }
        public string ParamName { get; set; }
        public string ParamLabel { get; set; }
        public bool IsHide { get; set; }
        public int? IndexFather { get; set; }
        public List<ReportsParamsValidValues> ValidValues { get; set; }
    }

    public class ReportsParamsValidValues
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string IdFather { get; set; }

    }

    public enum ParamType
    {
        String = 1,
        DateTime = 2,
        Integer = 3,
        ValidValues = 4
    }
}
