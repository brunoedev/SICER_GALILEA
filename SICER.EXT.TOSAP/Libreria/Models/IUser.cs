using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models
{
    [DataContract]
    public class IUser
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public IUserResult.Data[] data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    namespace IUserResult
    {
        [DataContract]
        public class Data
        {
            [DataMember]
            public int Id { get; set; }
            [DataMember]
            public int Index { get; set; }
            [DataMember]
            public string EmployCod { get; set; }
            [DataMember]
            public string AliasName { get; set; }
            [DataMember]
            public string FirstName { get; set; }
            [DataMember]
            public string LastName { get; set; }
            [DataMember]
            public string Email { get; set; }
            [DataMember]
            public string Department { get; set; }
            [DataMember]
            public string Position { get; set; }
            [DataMember]
            public string LastLogin { get; set; }
        }
    }
}
