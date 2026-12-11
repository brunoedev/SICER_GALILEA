using SICER.EXT.TOSAP.Libreria.Domains;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models
{
    [DataContract]
    public class RequestDetailModel
    {

        //[DataMember]
        //public int IdItem { get; set; } // Id of the approved item
        //[DataMember]
        //public int ObjectType { get; set; } // Expense = 1, FundReq = 2

        [DataMember]
        public FundRequest fundRequest { get; set; } // Solicitud de fondo aprobada
        [DataMember]
        public Expense expense { get; set; } // Gasto aprobado
    }
}
