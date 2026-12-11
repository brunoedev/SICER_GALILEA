using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TOSCR.Libreria.DTOs
{
    public class TpFundGetCommitTpBalanceModel
    {
        public string idTpFund { get; set; }
        public string commitBalance { get; set; }
        public string currCode { get; set; }
        public string exchangeRate { get; set; }
    }
}
