using Newtonsoft.Json;

namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Exception
{
    public class XsExceptionHandler
    {
        public XsExceptionHandler(string content)
        {
            var exception = JsonConvert.DeserializeObject<ErrorResponseModel>(content);

            response = exception;
            ErrorMessage = response != null ? response.message : string.Empty;
        }

        public ErrorResponseModel response { get; set; }

        public string ErrorMessage { get; set; }
    }
}
