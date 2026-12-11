using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models.Reporting
{
    /// <summary>
    /// Modelo para el reporte "Saldo de provisiones de fondos por cliente" - Originalmente desarrollado para REM (Rodrigo Elias & Medrano)
    /// </summary>   
    [DataContract]
    public class TpFundRpt1
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public TpFundRpt1Result.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace TpFundRpt1Result
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Index { get; set; }
            [DataMember]
            public string Abogado { get; set; }
            [DataMember]
            public string ClienteCodigo { get; set; }
            [DataMember]
            public string ClienteNombre { get; set; }
            [DataMember]
            public decimal SaldoEnMN { get; set; }
            [DataMember]
            public string SaldoEnMNstr { get; set; }
            [DataMember]
            public decimal SaldoEnME { get; set; }
            [DataMember]
            public string SaldoEnMEstr { get; set; }
        }
    }
}
