namespace SICER.EXT.TOSAP.Libreria.Models
{
    public class ServiceActivityModel
    {

        public int Id { get; set; }

        public string CompanyName { get; set; }

        public string ActivityId { get; set; }

        public string ActivityTypeName { get; set; }

        public string ObjectTypeName { get; set; }

        public string ObjectSubTypeName { get; set; }

        public string ObjectID { get; set; }

        public string ActivityCode { get; set; }

        public string ActivityMessage { get; set; }

        public string ExecutionDateStr { get; set; }

        public string IsHidden { get; set; }

        public string UpdateAtStr { get; set; }

        public string UpdUserName { get; set; }
    }
}
