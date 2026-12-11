
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SICER.EXT.TOSAP.Libreria.Models.Reporting
{
    /// <summary>
    /// Modelo para el reporte de aprobadores y documentos pendientes de aprobación
    /// </summary>
    [DataContract]
    public class StandardRpt4
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public int status { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public List<spGetStandardReport4_Result> data { get; set; }
        [DataMember]
        public int size { get; set; }
    }

    public partial class spGetStandardReport4_Result
    {
        public Nullable<long> Row_ { get; set; }
        public Nullable<int> Pendings { get; set; }
        public string ApprovName { get; set; }
        public string PolicyName { get; set; }
        public string DocumentType { get; set; }
        public string DocumentSubType { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public string DocSendDate { get; set; }
        public string EmployName { get; set; }
        public string DocumentTotal { get; set; }
        public string DocComments { get; set; }
        public int ReviewLevel { get; set; }
    }

}
