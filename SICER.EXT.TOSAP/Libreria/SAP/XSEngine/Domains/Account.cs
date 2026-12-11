namespace SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Domains
{
    public class GetSAPAccountInfoResult
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public GetSAPAccountInfoResultDet.Datum[] data { get; set; }
        public int size { get; set; }
    }

    namespace GetSAPAccountInfoResultDet
    {
        public class Datum
        {
            public string AcctCode { get; set; }
            public string AcctName { get; set; }
            public string ACTCURR { get; set; }
            public string LOCMANTRAN { get; set; }
            public string FINANSE { get; set; }
            public string INDEX { get; set; }
        }
    }
}
