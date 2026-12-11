namespace SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Domains
{
    public class Series
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public Datum[] data { get; set; }
        public int size { get; set; }
    }

    public class Datum
    {
        public string ObjectCode { get; set; }
        public int Series { get; set; }
        public string SeriesName { get; set; }
        public string IsManual { get; set; }
    }

}
