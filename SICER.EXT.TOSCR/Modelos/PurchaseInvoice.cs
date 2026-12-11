using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TOSCR.Modelos
{
    public class PurchaseInvoice
    {
        public int DocEntry { get; set; }
        public string CardCode { get; set; }
        public string U_SCR_TOS { get; set; }
        public string U_SCR_COS { get; set; }
    }
}
