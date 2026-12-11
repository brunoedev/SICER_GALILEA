using System.Collections.Generic;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Domains
{
    public class GetProjectsResult
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public List<GetProjectsResultDet.Datum> data { get; set; }
        public int size { get; set; }
    }

    namespace GetProjectsResultDet
    {
        public class Datum
        {
            public string PrjCode { get; set; }
            public string PrjName { get; set; }
        }
    }
}
