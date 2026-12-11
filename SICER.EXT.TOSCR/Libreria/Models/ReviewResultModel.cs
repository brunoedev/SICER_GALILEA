using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models
{
    [DataContract]
    public class ReviewResultModel
    {
        /// <summary>
        /// Id Company
        /// </summary>
        [DataMember]
        public int IdCompany { get; set; }
        /// <summary>
        /// Id Requesting user 
        /// </summary>
        [DataMember]
        public int IdRequestUser { get; set; }
        /// <summary>
        /// Requesting user name 
        /// </summary>
        [DataMember]
        public string RequestUserName { get; set; }
        /// <summary>
        /// Id Approver User
        /// </summary>
        [DataMember]
        public int IdApprUser { get; set; }
        /// <summary>
        /// Approver User Name
        /// </summary>
        [DataMember]
        public string ApprUserName { get; set; }
        /// <summary>
        /// Reason for rejection or reason for approval
        /// </summary>
        [DataMember]
        public string Reason { get; set; }
        /// <summary>
        /// Aprobado = 1, Rechazado = 2 (Para solicitudes de fondo y revisión de gastos)
        /// Finalizado/cerrado = 1, Devuelto = 2 (Para revisión de informes de gastos)
        /// </summary>
        [DataMember]
        public int ReqState { get; set; }
        /// <summary>
        /// Cuenta bancaria que se utilizará la realizar el pago por la apertura de fondo
        /// </summary>
        [DataMember]
        public string AccountCode { get; set; }
        /// <summary>
        /// 1=Transferencia, 2=Efectivo, 3=Cheque
        /// </summary>
        [DataMember]
        public int PaymentMethod { get; set; }
        /// <summary>
        /// Fecha de operación o fecha de transferencia
        /// </summary>
        [DataMember]
        public DateTime? OperationDate { get; set; }
        /// <summary>
        /// Código de operación o número de transacción bancaria
        /// </summary>
        [DataMember]
        public string OperationCode { get; set; }
        /// <summary>
        /// Importe para la apertura del fondo
        /// </summary>
        [DataMember]
        public decimal TransAmnt { get; set; }
        /// <summary>
        /// Moneda para la apertura del fondo
        /// </summary>
        [DataMember]
        public string TransCurr { get; set; }
        /// <summary>
        /// Tipo de cambio utilizado para la apertura del fondo
        /// </summary>
        [DataMember]
        public Nullable<decimal> TransRate { get; set; }
        /// <summary>
        /// ID de la solicitud de fondo aprobada / rechazada
        /// </summary>
        [DataMember]
        public Nullable<int> IdFundRequest { get; set; }
        /// <summary>
        /// ID del gasto aprobado / rechazado
        /// </summary>
        [DataMember]
        public Nullable<int> IdExpense { get; set; }
        /// <summary>
        /// Id del reporte de gasto enviado
        /// </summary>
        [DataMember]
        public Nullable<int> IdExpReport { get; set; }
        /// <summary>
        /// URL de acceso a la solicitud / informe pendiente de revisión para el aprobador.
        /// </summary>
        [DataMember]
        public string ObjectUri { get; set; }
    }
}
