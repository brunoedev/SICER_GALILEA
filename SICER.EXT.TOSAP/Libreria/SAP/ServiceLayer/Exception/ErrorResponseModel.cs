namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Exception
{
    public class ServiceLayerException
    {
        public ErrorResponseModel error { get; set; }
    }


    public class ErrorResponseModel
    {
        public int code { get; set; }
        public Message message { get; set; }
    }

    public class Message
    {
        public string lang { get; set; }
        public string value { get; set; }
    }
}
