namespace SICER.EXT.TOSCR.Libreria.SAP.oDataWebApi.Exception
{
    public class ErrorResponseModel
    {
        public Error error { get; set; }
    }

    public class Error
    {
        public string code { get; set; }
        public string message { get; set; }
    }
}
