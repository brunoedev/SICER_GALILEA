using System.Runtime.Serialization;

namespace SICER.EXT.TOSCR.Libreria.Models
{
    [DataContract]
    public class ResetPassword
    {
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Token { get; set; }
    }
}
