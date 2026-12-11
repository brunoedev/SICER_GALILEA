using System.Collections.Generic;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Domains
{
    public class SearchPurchaseInvoiceResult
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public List<SearchPurchaseInvoiceResultDet.Datum> data { get; set; }
        public int size { get; set; }
    }

    namespace SearchPurchaseInvoiceResultDet
    {
        public class Datum
        {
            public int DocEntry { get; set; }
        }
    }

}
