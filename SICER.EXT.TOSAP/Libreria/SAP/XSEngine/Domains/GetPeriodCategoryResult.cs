using System.Collections.Generic;

namespace SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Domains
{
    public class GetPeriodCategoryResult
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public List<GetPeriodCategoryResultDet.Datum> data { get; set; }
        public int size { get; set; }
    }

    namespace GetPeriodCategoryResultDet
    {
        public class Datum
        {
            public string GLGainXdif { get; set; }
            public string GLLossXdif { get; set; }
        }
    }

}
