using System;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Domains
{
    [DataContract]
    public class File_Base
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdCompany { get; set; }
        [DataMember]
        public Nullable<int> IdExpense { get; set; }
        [DataMember]
        public Nullable<int> IdExpReport { get; set; }
        [DataMember]
        public Nullable<int> SrlNmbr { get; set; }
        [DataMember]
        public byte[] Chart { get; set; }
        [DataMember]
        public string FilePath { get; set; }
        [DataMember]
        public string FileName { get; set; }
        [DataMember]
        public string FileExtension { get; set; }
        [DataMember]
        public string Original { get; set; }
        [DataMember]
        public string Large { get; set; }
        [DataMember]
        public string Medium { get; set; }
        [DataMember]
        public string Small { get; set; }
        [DataMember]
        public System.DateTime CreatedAt { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UpdateAt { get; set; }
        [DataMember]
        public int IdCreaUser { get; set; }
        [DataMember]
        public Nullable<int> IdUpdUser { get; set; }
        [DataMember]
        public bool IsDeleted { get; set; }
        [DataMember]
        public bool IsArchived { get; set; }

    }

    [DataContract]
    public class File : File_Base
    {
        [DataMember]
        public Company Company { get; set; }
        //[DataMember]
        //public Expense Expense { get; set; }
        //[DataMember]
        //public ExpReport ExpReport { get; set; }
        //[DataMember]
        //public User User { get; set; }
    }
}
