using System.Collections.Generic;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Domains
{
    public class Invoices_Base
    {
        public string CardCode { get; set; }
        public List<DocumentLines> DocumentLines { get; set; }
    }
    public class Invoices : Invoices_Base
    {

    }
}
