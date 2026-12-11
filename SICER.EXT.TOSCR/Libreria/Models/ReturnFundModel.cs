using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models
{
    /// <summary>
    /// Modelo para la devolución de fondo de clientes
    /// </summary>
    [DataContract]
    public class ReturnFundModel
    {
        [DataMember]
        public string IdCompany { get; set; }
        [DataMember]
        public string IdFund { get; set; }
        [DataMember]
        public decimal ReturnAmnt { get; set; }
        [DataMember]
        public decimal ReturnAmntFC { get; set; }
        [DataMember]
        public decimal ExchangeRate { get; set; }
        [DataMember]
        public string Currency { get; set; }
    }
}
