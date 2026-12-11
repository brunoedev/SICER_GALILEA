using System.Runtime.Serialization;


namespace SICER.EXT.TOSCR.Libreria.Models
{
    [DataContract]
    public class FundAlert
    {
        /// <summary>
        /// 1=Vencimiento ...
        /// </summary>        
        [DataMember]
        public int FundAlertType { get; set; }
        /// <summary>
        /// 1=Email, 2=SMS (not implement) ...
        /// </summary>        
        [DataMember]
        public int NotificationType { get; set; }
        /// <summary>
        /// Id del fondo
        /// </summary>
        [DataMember]
        public int IdFund { get; set; }
        /// <summary>
        /// 0=Enviado, 1=Fallido
        /// </summary>
        [DataMember]
        public int Result { get; set; }
        /// <summary>
        /// Mensaje de error
        /// </summary>
        [DataMember]
        public string ErrorMessage { get; set; }
    }
}
