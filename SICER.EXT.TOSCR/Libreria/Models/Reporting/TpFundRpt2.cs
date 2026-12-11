using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models.Reporting
{
    /// <summary>
    /// Modelo para el reporte "Detalle de gastos de provisión de fondos de cliente" - Originalmente desarrollado para REM (Rodrigo Elias & Medrano)
    /// </summary>   
    [DataContract]
    public class TpFundRpt2
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public TpFundRpt2Result.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace TpFundRpt2Result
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
            public string PlanillaCodigo { get; set; } // StrUsFldVls_1
            [DataMember]
            public string PlanillaFecha { get; set; } // StrUsFldVls_2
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
            public decimal GastoAplicado { get; set; }
            [DataMember]
            public string GastoAplicadoStr { get; set; }
            [DataMember]
            public decimal SaldoAl { get; set; }
            [DataMember]
            public string SaldoAlStr { get; set; }

            //**/**/**/**/**/**/**/**/**/**/**/**/**/

            [DataMember]
            public string FechaEmision { get; set; }
            [DataMember]
            public string FechaPago { get; set; }
            [DataMember]
            public string Documento { get; set; }
            [DataMember]
            public string RazonSocial { get; set; }
            [DataMember]
            public string DetalleGasto { get; set; }
            [DataMember]
            public string OperacionEfectuada { get; set; }
            [DataMember]
            public decimal ImporteTotal { get; set; }
            [DataMember]
            public string ImporteTotalStr { get; set; }
            [DataMember]
            public decimal ImporteAplicado1 { get; set; }
            [DataMember]
            public string ImporteAplicado1Str { get; set; }
            [DataMember]
            public decimal TipoDeCambio { get; set; }
            [DataMember]
            public decimal ImporteAplicado2 { get; set; }
            [DataMember]
            public string ImporteAplicado2Str { get; set; }
        }
    }
}
