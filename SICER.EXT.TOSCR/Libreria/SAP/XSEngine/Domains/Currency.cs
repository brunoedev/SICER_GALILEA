using System.Collections.Generic;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Domains
{
    public class GetRateResult
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public List<GetRateResultDet.Datum> data { get; set; }
        public int size { get; set; }
    }

    namespace GetRateResultDet
    {
        public class Datum
        {
            public string Rate { get; set; }
        }
    }

}
