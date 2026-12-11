using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models.Reporting
{
    /// <summary>
    /// Modelo para el reporte de movilidades o plantilla de movilidad
    /// </summary>
    [DataContract]
    public class StandardRpt3
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public StandardRpt3Result.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }


    namespace StandardRpt3Result
    {
        [DataContract]
        public class Data
        {
            /*Cabecera*/
            [DataMember]
            public string CompanyName { get; set; }
            [DataMember]
            public string CompanyCode { get; set; }
            [DataMember]
            public string StrDateFrom { get; set; }
            [DataMember]
            public string StrDateTo { get; set; }
            [DataMember]
            public string StrYear { get; set; }
            [DataMember]
            public string Currency { get; set; }
            [DataMember]
            public string StrDeductible { get; set; }
            [DataMember]
            public string StrExcess { get; set; }
            [DataMember]
            public string StrDeductText { get; set; }

            /*Detalle*/

            /// <summary>
            /// Fecha de la movilidad
            /// </summary>
            [DataMember]
            public string StrDocDate { get; set; }
            /// <summary>
            /// Nombres y apellidos del trabajador
            /// </summary>
            [DataMember]
            public string EmployName { get; set; }
            /// <summary>
            /// Motivo o comentarios
            /// </summary>
            [DataMember]
            public string Comments { get; set; }
            /// <summary>
            /// Desplazamiento: Origen
            /// </summary>
            [DataMember]
            public string StartingPoint { get; set; }
            /// <summary>
            /// Desplazamiento: Destino
            /// </summary>
            [DataMember]
            public string ArrivalPoint { get; set; }
            /// <summary>
            /// Datos del trabajador: documento
            /// </summary>
            [DataMember]
            public string EmployDocument { get; set; }

            /// <summary>
            /// Importe de la movilidad formateado
            /// </summary>
            [DataMember]
            public string ImportStr { get; set; }

            [DataMember]
            public string AmtMaxMobStr { get; set; }
            [DataMember]
            public string DeductibleStr { get; set; }
            [DataMember]
            public string ExcessStr { get; set; }
        }
    }
}
