namespace SICER.EXT.TOSAP.Libreria.Exception
{
    public class FundException
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Capa { get; set; } = "OSL.WCF.SERVICES";
    }
}
