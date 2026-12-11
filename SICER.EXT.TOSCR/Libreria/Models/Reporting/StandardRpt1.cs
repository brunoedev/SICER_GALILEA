using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models.Reporting
{
    [DataContract]
    public class StandardRpt1
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public StandardRpt1Result.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace StandardRpt1Result
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Index { get; set; }
            /// <summary>
            /// ID Fondo
            /// </summary>
            [DataMember]
            public string FundCode { get; set; }
            /// <summary>
            /// Nombre de fondo 
            /// </summary>
            [DataMember]
            public string FundName { get; set; }
            /// <summary>
            /// Política de Gastos (Nombre real: "Política de fondo")
            /// </summary>
            [DataMember]
            public string PolicyName { get; set; }
            /// <summary>
            /// Empresa
            /// </summary>
            [DataMember]
            public string CompanyName { get; set; }
            /// <summary>
            /// Asignado a (ID)
            /// </summary>
            [DataMember]
            public string OwnerUserCode { get; set; }
            /// <summary>
            /// Asignado a (Nombre)
            /// </summary>
            [DataMember]
            public string OwnerUserName { get; set; }
            /// <summary>
            /// Creado por (ID)
            /// </summary>
            [DataMember]
            public string CreatorUserCode { get; set; }
            /// <summary>
            /// Creado por (Nombre)
            /// </summary>
            [DataMember]
            public string CreatorUserName { get; set; }
            /// <summary>
            /// Creación
            /// </summary>
            [DataMember]
            public string CreateDateStr { get; set; }
            /// <summary>
            /// Abonos
            /// </summary>
            [DataMember]
            public decimal Deposits { get; set; }
            /// <summary>
            /// Abonos
            /// </summary>
            [DataMember]
            public string DepositsStr { get; set; }
            /// <summary>
            /// Cargos
            /// </summary>
            [DataMember]
            public decimal Charges { get; set; }
            /// <summary>
            /// Cargos
            /// </summary>
            [DataMember]
            public string ChargesStr { get; set; }
            /// <summary>
            /// Saldo: 2,500.00 PEN
            /// </summary>
            [DataMember]
            public decimal Balance { get; set; }
            /// <summary>
            /// Saldo: 2,500.00 PEN
            /// </summary>
            [DataMember]
            public string BalanceStr { get; set; }
            /// <summary>
            /// Descripción
            /// </summary>
            [DataMember]
            public string Description { get; set; }

            /// <summary>
            /// Detalle: Movimientos
            /// </summary>
            [DataMember]
            public string TransDescrip { get; set; }
            /// <summary>
            /// Detalle: Fecha
            /// </summary>
            [DataMember]
            public string TransDateStr { get; set; }
            /// <summary>
            /// Detalle: Abono
            /// </summary>
            [DataMember]
            public decimal Debit { get; set; }
            /// <summary>
            /// Detalle: Abono
            /// </summary>
            [DataMember]
            public string DebitStr { get; set; }
            /// <summary>
            /// Detalle: Cargo
            /// </summary>
            [DataMember]
            public decimal Credit { get; set; }
            /// <summary>
            /// Detalle: Cargo
            /// </summary>
            [DataMember]
            public string CreditStr { get; set; }
        }
    }
}
