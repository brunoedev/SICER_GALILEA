using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models.Reporting
{

    [DataContract]
    public class StandardRpt2
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public StandardRpt2Result.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace StandardRpt2Result
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public ExpReportData[] expReportData { get; set; }
        }

        [DataContract]
        public class ExpReportData
        {
            [DataMember]
            public long Index { get; set; }
            /// <summary>
            /// ID Informe
            /// </summary>
            [DataMember]
            public int ReportId { get; set; }
            /// <summary>
            /// ID Informe
            /// </summary>
            [DataMember]
            public string ReportNbr { get; set; }
            /// <summary>
            /// Título del informe  
            /// </summary>
            [DataMember]
            public string ReportTitle { get; set; }
            /// <summary>
            /// Tipo de informe (Rendición de fondo / Reembolso de gastos)
            /// </summary>
            [DataMember]
            public string ReportTypeName { get; set; }
            /// <summary>
            /// ID Fondo (Solo aplica cuando el informe es de tipo "Rendición de fondo")
            /// </summary>
            [DataMember]
            public string FundCode { get; set; }
            /// <summary>
            /// Nombre de fondo (Solo aplica cuando el informe es de tipo "Rendición de fondo")
            /// </summary>
            [DataMember]
            public string FundName { get; set; }
            /// <summary>
            /// Política de gastos
            /// </summary>
            [DataMember]
            public string PolicyName { get; set; }
            /// <summary>
            /// Empresa
            /// </summary>
            [DataMember]
            public string CompanyName { get; set; }
            /// <summary>
            /// Creado por(ID)
            /// </summary>
            [DataMember]
            public string CreatorUserCode { get; set; }
            /// <summary>
            /// Creado por(Nombre)
            /// </summary>
            [DataMember]
            public string CreatorUserName { get; set; }
            /// <summary>
            /// Aprobado por(ID)
            /// </summary>
            [DataMember]
            public string LastAppvUserCode { get; set; }
            /// <summary>
            /// Aprobado por(Nombre)
            /// </summary>
            [DataMember]
            public string LastAppvUserName { get; set; }
            /// <summary>
            /// Creación
            /// </summary>
            [DataMember]
            public string CreateDateStr { get; set; }
            /// <summary>
            /// Importe recibido / entregado
            /// </summary>
            [DataMember]
            public decimal TransAmnt { get; set; }
            /// <summary>
            /// Importe recibido / entregado
            /// </summary>
            [DataMember]
            public string TransAmntStr { get; set; }
            /// <summary>
            /// Total del reporte
            /// </summary>
            [DataMember]
            public decimal ReportTotal { get; set; }
            /// <summary>
            /// Total del reporte
            /// </summary>
            [DataMember]
            public string ReportTotalStr { get; set; }
            /// <summary>
            /// Total aprobado
            /// </summary>
            [DataMember]
            public decimal RepTtlApprvd { get; set; }
            /// <summary>
            /// Total aprobado
            /// </summary>
            [DataMember]
            public string RepTtlApprvdStr { get; set; }
            /// <summary>
            /// Descripción
            /// </summary>
            [DataMember]
            public string Description { get; set; }

            /// <summary>
            /// Detalle: Fecha de emisión
            /// </summary>
            [DataMember]
            public string DocDateStr { get; set; }
            /// <summary>
            /// Detalle: Subtipo de gasto
            /// </summary>
            [DataMember]
            public string DocSubTypeName { get; set; }
            /// <summary>
            /// Detalle: Documento
            /// </summary>
            [DataMember]
            public string DocTypeFolio { get; set; }
            /// <summary>
            /// Detalle: Razón social
            /// </summary>
            [DataMember]
            public string SupplierName { get; set; }
            /// <summary>
            /// Detalle: Detalle del gasto
            /// </summary>
            [DataMember]
            public string ExpDescrip { get; set; }
            /// <summary>
            /// Detalle: Total del documento
            /// </summary>
            [DataMember]
            public decimal DocTotal { get; set; }
            /// <summary>
            /// Detalle: Total del documento
            /// </summary>
            [DataMember]
            public string DocTotalStr { get; set; }
            /// <summary>
            /// Detalle: Tasa de cambio
            /// </summary>
            [DataMember]
            public decimal ExchRate { get; set; }
            /// <summary>
            /// Detalle: Tasa de cambio
            /// </summary>
            [DataMember]
            public string ExchRateStr { get; set; }
            /// <summary>
            /// Detalle: Total aplicado
            /// </summary>
            [DataMember]
            public decimal TotalApplied { get; set; }
            /// <summary>
            /// Detalle: Total aplicado
            /// </summary>
            [DataMember]
            public string TotalAppliedStr { get; set; }
        }
    }
}
