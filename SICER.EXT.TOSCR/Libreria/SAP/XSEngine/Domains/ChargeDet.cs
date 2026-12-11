namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Domains
{
    public class ChargeDet
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public GetChargeDetDet.Datum[] data { get; set; }
        public int size { get; set; }
    }

    namespace GetChargeDetDet
    {

        public class Datum
        {
            public string U_MSS_NUEN { get; set; }
            public string U_MSS_DESC { get; set; }
            public string U_MSS_MNPC { get; set; }
        }

    }

}
