using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models.Reporting
{
    /// <summary>
    /// Modelo para el reporte "Provisión de fondos por cliente" - Originalmente desarrollado para REM (Rodrigo Elias & Medrano)
    /// </summary>   
    [DataContract]
    public class TpFundRpt3
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public TpFundRpt3Result.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace TpFundRpt3Result
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Index { get; set; }
            [DataMember]
            public string ClienteCodigo { get; set; }
            [DataMember]
            public string ClienteNombre { get; set; }
            [DataMember]
            public string EncargoCodigo { get; set; }
            [DataMember]
            public string EncargoNombre { get; set; }

            //**/**/**/**/**/**/**/**/**/**/**/**/**/

            [DataMember]
            public string PlanillaNumero { get; set; }
            [DataMember]
            public string PlanillaFecha { get; set; }
            [DataMember]
            public string CodigoDeFondo { get; set; }
            [DataMember]
            public string FechaDeApertura { get; set; }
            [DataMember]
            public string Moneda { get; set; }
            [DataMember]
            public decimal MontoInicial { get; set; }
            [DataMember]
            public string MontoInicialStr { get; set; }
            [DataMember]
            public decimal Saldo { get; set; }
            [DataMember]
            public string SaldoStr { get; set; }
        }
    }
}
